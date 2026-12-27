# mistythicket · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a tired farmer](#i03886) · [Bidils the Quickhand](#i03887) · [Blixkin Entopop](#i03888) · [Bronin Higginsbot](#i03889) · [Deputy Asler](#i03890) · [Deputy Budo](#i03891) · [Deputy Drebo](#i03892) · [Deputy Eigon](#i03893) · [Deputy Felp](#i03894) · [Deputy Keld](#i03895) · [Deputy Looh](#i03896) · [Deputy Poolt](#i03897) · [Deputy Tagil](#i03898) · [Deputy Vastin](#i03899) · [Ella Foodcrafter](#i03900) · [Ember](#i03901) · [epicurean halfling](#i03907) · [Fajio Knejo](#i03902) · [Gunrich](#i03903) · [Joogl Honeybugger](#i03904) · [Lil Honeybugger](#i03905) · [Roha Jumthief](#i03906)

## I03886

**a tired farmer** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistythicket/%2523a_tired_farmer.lua)

Empty file. No dialogue inferred.

## I03887

**Bidils the Quickhand** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistythicket/Bidils_the_Quickhand.lua)

Empty file. No dialogue inferred.

## I03888

**Blixkin Entopop** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistythicket/Blixkin_Entopop.lua)

NPC candidates 415049

**Inputs** · hail / spiders / ember / swarms / beetles / don't have a bug collection box \| dont have a bug collection box / collection / list

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_waypoint\_arrive · 7 | e.wp == 2 or e.wp == 9 or e.wp == 14 or e.wp == 21 or e.wp == 24 | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistythicket/Blixkin_Entopop.lua#L8) Ember, girl · question • signal Ember · 33065, 1 |
| event\_signal · - | — | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistythicket/Blixkin_Entopop.lua#L14) Stay, close, girl |
| event\_combat · - | — | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistythicket/Blixkin_Entopop.lua#L18) question |
| event\_say · 22 | e.message:findi("hail") | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistythicket/Blixkin_Entopop.lua#L23) \[spiders / beetles / bug collection / swarm\] · Blixkin, Entopop, assortment, collection, extensive, halflings, wonderful · warning, greeting, question · variable |
| event\_say · 24 | e.message:findi("spiders") | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistythicket/Blixkin_Entopop.lua#L25) \[Ember\] · Ember, adventurers, beetles, hunting, popular, species · request, hunt |
| event\_say · 26 | e.message:findi("ember") | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistythicket/Blixkin_Entopop.lua#L27) Ember, faithful, thicket, beetle, plenty, raised · standing |
| event\_say · 28 | e.message:findi("swarms") | [L29 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistythicket/Blixkin_Entopop.lua#L29) \[Ember\] · Bugs, Ember, squishing, attacked, species, better, defend |
| event\_say · 30 | e.message:findi("beetles") | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistythicket/Blixkin_Entopop.lua#L31) \[Ember\] · Ember, adventurers, beetles, hunting, popular, species · request, hunt |
| event\_say · 32 | e.message:findi("don't have a bug collection box") or e.message:findi("dont have a bug collection box") | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistythicket/Blixkin_Entopop.lua#L33) \[list\] · instructions, collection, collect, prepare, follow · request • SummonItem Bug Collection Box #17922 |
| event\_say · 35 | e.message:findi("collection") | [L36 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistythicket/Blixkin_Entopop.lua#L36) \[don't have a bug collection box\] · Ember, collection, exception, collect, admire, colors · request, gratitude • SummonItem Want List #18011 |
| event\_say · 38 | e.message:findi("list") | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistythicket/Blixkin_Entopop.lua#L39) Hold, another, done, list, lose, onto · question • SummonItem Want List #18011 |
| event\_trade · 46 | Complete Bug Collection #13268 + Want List #18011 | [L47 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistythicket/Blixkin_Entopop.lua#L47) Excellent, collection, promised, better, reward, gets · gratitude • SummonItem pool Potion of Poison Warding #14010 \| Silver Bracelet #13281 \| Bracelet of Beetlekind #13280 \| Spider Venom #14015 \| Stalking Probe #16875 • Faction Merchants of Rivervale #292 12 • Faction Deeppockets #241 12 • Faction Guardians of the Vale #263 12 • Faction Mayor Gubbin #286 12 • Faction Coalition of TradeFolk III #5015 -15 • AddEXP 65 • GiveCash 0, 8, 3, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03889

**Bronin Higginsbot** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistythicket/Bronin_Higginsbot.lua)

NPC candidates 415057

**Inputs** · hail / shard / small favor / second piece of the gem

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistythicket/Bronin_Higginsbot.lua#L8) Rivervale, Travel, dangerous, friend, safely, times, woods · directions, greeting |
| event\_say · 9 | e.message:findi("shard") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistythicket/Bronin_Higginsbot.lua#L10) \[small favor\] · Searching, blasted, emerald, nothing, gladly, favor · request, question |
| event\_say · 11 | e.message:findi("small favor") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistythicket/Bronin_Higginsbot.lua#L12) Slaythe, Wall, presence, emerald, passing, reports, tracked · request, directions • spawn2 Slaythe · 33146, 0, 0, 893.00, 664.00, -34.73, 0 |
| event\_say · 14 | e.message:findi("second piece of the gem") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistythicket/Bronin_Higginsbot.lua#L15) Kelethin, Gem, Tunare, emerald, forest, guilds, hidden, second |
| event\_trade · 21 | Bloody Shank #13110 | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistythicket/Bronin_Higginsbot.lua#L22) Highkeep, Guards, Bronin, Higginsbot, alive, sent • Faction Deeppockets #241 -25 • Faction Circle of Unseen Hands #223 -25 • Faction Merchants of Rivervale #292 25 • Faction Coalition of Tradefolk Underground #336 -25 • Faction Carson McCabe #329 -25 • attack player.Name |
| event\_trade · 29 | Froglok Leg #12192 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistythicket/Bronin_Higginsbot.lua#L30) \[second piece of the gem\] · Slaythe, Highkeep, Highpass, Bank, Clerk, Kelethin, strongboxes, complete, defeated, emerald, better · request • Faction Deeppockets #241 10 • Faction Circle of Unseen Hands #223 10 • Faction Merchants of Rivervale #292 -10 • Faction Coalition of Tradefolk Underground #336 10 • Faction Carson McCabe #329 10 • AddEXP 500 • SummonItem H.K. 106 #12193 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03890

**Deputy Asler** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistythicket/Deputy_Asler.lua)

Empty file. No dialogue inferred.

## I03891

**Deputy Budo** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistythicket/Deputy_Budo.lua)

Empty file. No dialogue inferred.

## I03892

**Deputy Drebo** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistythicket/Deputy_Drebo.lua)

Empty file. No dialogue inferred.

## I03893

**Deputy Eigon** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistythicket/Deputy_Eigon.lua)

Empty file. No dialogue inferred.

## I03894

**Deputy Felp** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistythicket/Deputy_Felp.lua)

Empty file. No dialogue inferred.

## I03895

**Deputy Keld** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistythicket/Deputy_Keld.lua)

Empty file. No dialogue inferred.

## I03896

**Deputy Looh** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistythicket/Deputy_Looh.lua)

Empty file. No dialogue inferred.

## I03897

**Deputy Poolt** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistythicket/Deputy_Poolt.lua)

Empty file. No dialogue inferred.

## I03898

**Deputy Tagil** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistythicket/Deputy_Tagil.lua)

Empty file. No dialogue inferred.

## I03899

**Deputy Vastin** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistythicket/Deputy_Vastin.lua)

Empty file. No dialogue inferred.

## I03900

**Ella Foodcrafter** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistythicket/Ella_Foodcrafter.lua)

NPC candidates 415050

**Inputs** · hail / two tasks / second task

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistythicket/Ella_Foodcrafter.lua#L8) i've |
| event\_say · 9 | e.message:findi("two tasks") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistythicket/Ella_Foodcrafter.lua#L10) That's, First, Plain, Cleanses, energies, sounding, walker's, earth's, focuses · directions • SummonItem Shiny Tin Bowl #17860 |
| event\_say · 12 | e.message:findi("second task") | [L13 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistythicket/Ella_Foodcrafter.lua#L13) Second, Seek, strengthened, knowledge, ancient, finding, special · directions |
| event\_trade · 19 | Earth Stained Note #18959 | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistythicket/Ella_Foodcrafter.lua#L20) someone, waiting, tasks, i've · request |
| event\_trade · 21 | Hardened Mixture #20473 + Runecrested Bowl #20460 | [L22 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistythicket/Ella_Foodcrafter.lua#L22) Nature's, Gem, extraordinary, completeness, hopefully, restored, yourself · request • SummonItem Softly Glowing Stone #20462 |
| event\_trade · 24 | Warmly Glowing Stone #20468 | [L25 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistythicket/Ella_Foodcrafter.lua#L25) Innoruuk, Faydwer, Antonica, Kunark, Xanuusus, responsibility, conjunction, continents, corruption, corrupted · gratitude, standing · variable • SummonItem Elaborate Scimitar #20440 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03901

**Ember** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistythicket/Ember.lua)

Empty file. No dialogue inferred.

## I03907

**epicurean halfling** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistythicket/epicurean_halfling.lua)

Empty file. No dialogue inferred.

## I03902

**Fajio Knejo** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistythicket/Fajio_Knejo.lua)

NPC candidates 415051

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistythicket/Fajio_Knejo.lua#L8) having, fine, hope · greeting · variable |
| event\_trade · 14 | Torch of Misty #20532 | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistythicket/Fajio_Knejo.lua#L15) Run, Desert, Andad, Filla, friend, onward, torch · request • SummonItem Torch of Ro #20533 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03903

**Gunrich** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistythicket/Gunrich.lua)

Empty file. No dialogue inferred.

## I03904

**Joogl Honeybugger** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistythicket/Joogl_Honeybugger.lua)

Empty file. No dialogue inferred.

## I03905

**Lil Honeybugger** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistythicket/Lil_Honeybugger.lua)

Empty file. No dialogue inferred.

## I03906

**Roha Jumthief** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistythicket/Roha_Jumthief.lua)

Empty file. No dialogue inferred.


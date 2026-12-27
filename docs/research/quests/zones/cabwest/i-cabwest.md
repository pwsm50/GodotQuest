# Cabilis West · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a mortician](#i00740) · [an Iksar hermit](#i00741) · [Gryzil](#i00707) · [Harbinger Glosk](#i00708) · [Izarod Fristan](#i00709) · [Jaxxtz](#i00710) · [Jondin](#i00711) · [Kamzar](#i00712) · [Keeper Bile](#i00713) · [Keeper Pain](#i00714) · [Keeper Rott](#i00715) · [Lybar](#i00716) · [Marthor](#i00717) · [Master Kyvix](#i00718) · [Master Rixiz](#i00719) · [Master Xydoz](#i00720) · [Mohin](#i00721) · [Nihilist Yeegarn](#i00722) · [Nihilist Zeegarn](#i00723) · [player](#i00742) · [Sartar the Unrivaled](#i00724) · [Trooper Dagnav](#i00725) · [Trooper Eglo](#i00726) · [Trooper Egrephit](#i00727) · [Trooper Gegren](#i00728) · [Trooper Gryfkyz](#i00729) · [Trooper Hylpik](#i00730) · [Trooper Moggoz](#i00731) · [Trooper Ogmire](#i00732) · [Trooper Ozlot](#i00733) · [Trooper Ryzee](#i00734) · [Trooper Shyzin](#i00735) · [Trooper Tygar](#i00736) · [Trooper Xaxxot](#i00737) · [Trooper Yegmesh](#i00738) · [Yzilimn Pxikn](#i00739)

## I00740

**a mortician** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/a_mortician.lua)

NPC candidates 82012

**Inputs** · hail / mortar and pestle

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/a_mortician.lua#L7) overcome, thousand, corpses, sockets, desire · question |
| event\_say · 8 | e.message:findi("mortar and pestle") | [L9 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/a_mortician.lua#L9) indicating, throughout, dismissal, grotesque, material • SummonItem Grotesque Mortar and Pestle #17092 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00741

**an Iksar hermit** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/an_Iksar_hermit.lua)

NPC candidates 82040

**Inputs** · hail / great sorcerer

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/an_Iksar_hermit.lua#L10) \[great sorcerer\] · sorcerer, looking, person · question |
| event\_say · 11 | e.message:findi("great sorcerer") | Faction Brood of Kotiz #443 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00707

**Gryzil** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Gryzil.lua)

NPC candidates 82013

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Gryzil.lua#L6) Looking, Gauntlet, challenging, combatant, waiting, within, duel · question |

## I00708

**Harbinger Glosk** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Harbinger_Glosk.lua)

NPC candidates 82044

**Inputs** · hail / new revenant / forge of dalnir

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · 12 | player:HasItem(18207) | [L13 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Harbinger_Glosk.lua#L13) Iksar, Harbinger, Glosk, Necromancer, Open, addressing, inventory, reptilian, continue, darkness |
| say\_low\_faction · - | — | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Harbinger_Glosk.lua#L22) Brood, required, revenant, earned, trust · gratitude, standing |
| event\_say · 26 | e.message:findi("hail") | [L27 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Harbinger_Glosk.lua#L27) chanting, halts • [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Harbinger_Glosk.lua#L28) interrupt, reason, small, best, care · question |
| event\_say · 29>30 | e.message:findi("new revenant") → has\_revenant\_faction(e) | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Harbinger_Glosk.lua#L31) Four, Missing, Gems, Quest, Grand, Forge, Dalnir, Within, Sceptre, Revenant, Skullcap, incomplete, combine, command · request, directions • SummonItem Unfinished Sceptre #12873 |
| event\_say · 29>33 | e.message:findi("new revenant") → otherwise | say\_low\_faction say\_low\_faction e |
| event\_say · 36 | e.message:findi("forge of dalnir") | [L37 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Harbinger_Glosk.lua#L37) scratches, chin • [L38 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Harbinger_Glosk.lua#L38) Haggle, Baron, Dalnir, ancients, belonged, magickal, tolerate, ancient |
| event\_trade · 44 | Guild Summons #18207 | [L45 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Harbinger_Glosk.lua#L45) Another, Brood, Kotiz, Through, Keepers, Grotto, Iksar, Xydoz, apprentice, knowledge, scholars, ancient, circles · directions • SummonItem Drape of the Brood #12407 • AddEXP 500 • Faction Brood of Kotiz #443 100 • Faction Legion of Cabilis #441 25 |
| event\_trade · 51 | Sceptre of Emperor Vekin #12874 + Revenant Skullcap #4265 | [L52 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Harbinger_Glosk.lua#L52) presents, skullcap, glowing • [L53 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Harbinger_Glosk.lua#L53) Sorceror, adventures, sorcerers, treasured, forward, reading · variable • SummonItem Sorcerer Skullcap #4266 • Faction Legion of Cabilis #441 20 • Faction Brood of Kotiz #443 20 • AddEXP 10000 • GiveCash 0, 0, 0, 2 |
| event\_trade · 59 | Illegible Note: Boots #14794 | [L60 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Harbinger_Glosk.lua#L60) Show, Rixiz, test • SummonItem Illegible Note: Boots #14794 |
| event\_trade · 62 | Illegible Note: Greaves #14793 | [L63 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Harbinger_Glosk.lua#L63) Xydoz, test · request • SummonItem Illegible Note: Greaves #14793 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00709

**Izarod Fristan** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Izarod_Fristan.lua)

NPC candidates 82005

**Inputs** · hail / scrolls

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Izarod_Fristan.lua#L7) \[scrolls\] · knowledge, darkest, inhabit, minions, scrolls · directions, greeting, question · variable |
| event\_say · 8 | e.message:findi("scrolls") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Izarod_Fristan.lua#L9) Besides, convergence, defoliation, possession, successful, rewarded · request, directions |
| event\_trade · 15 | Spell: Convergence #19423 or Spell: Defoliation #19296 or Spell: Splurt #19294 or Spell: Thrall of Bones #19299 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Izarod_Fristan.lua#L16) Farewell, business, promised, gained, scroll, today • SummonItem pool Spell: Minion of Shadows #19297 \| Spell: Sacrifice #19421 \| Spell: Scent of Terris #19408 \| Spell: Shadowbond #19409 • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00710

**Jaxxtz** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Jaxxtz.lua)

NPC candidates 82011

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("Hail") | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Jaxxtz.lua#L4) purchase, supplies, special, anyway, eleven · greeting, question · variable |

## I00711

**Jondin** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Jondin.lua)

NPC candidates 82017

**Inputs** · hail / haggle baron / simple mission / fern flowers \| flower pouch / bone chips

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Jondin.lua#L8) \[Haggle Baron / simple mission\] · Haggle, Baron, adventurer, reasonable, governed, yourself, mission · greeting |
| event\_say · 9 | e.message:findi("haggle baron") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Jondin.lua#L10) Haggle, Baron, Klok, Dun, Ree, Tower, Death, Harbinger, Eator, forbidden, merchants, business, governed, powerful · conflict |
| event\_say · 11 | e.message:findi("simple mission") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Jondin.lua#L12) \[collect fern flowers / gather bone chips\] · appreciate, assistance, alchemist, presently, actually · request, gratitude |
| event\_say · 13 | e.message:findi("fern flowers") or e.message:findi("flower pouch") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Jondin.lua#L14) Outside, Collect, carnivorous, question, combine, flowers, flower · request, gratitude |
| event\_say · 13>15 | e.message:findi("fern flowers") or e.message:findi("flower pouch") → not player:HasItem(17025) and not player:HasItem(61003) | SummonItem Fern Flower Pouch #17025 |
| event\_say · 18 | e.message:findi("bone chips") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Jondin.lua#L19) skeletons, decaying, combine, granite, pebbles · request, directions |
| event\_trade · 25 | Full Fern Flower Pouch #61003 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Jondin.lua#L26) service, trouble, little, shield, coin · request, gratitude, trade • SummonItem Frogskin Shield #9026 • GiveCash 0, 0, math.random(1, 9), 0 • Faction Brood of Kotiz #443 2 • Faction Legion of Cabilis #441 1 • AddEXP 500 |
| event\_trade · 33 | Bone Granite Powder #12442 | [L34 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Jondin.lua#L34) Excellent, appreciation, alchemist, accept, token, fine • SummonItem Kromdul Toothpick #12443 • Faction Brood of Kotiz #443 5 • Faction Legion of Cabilis #441 5 • AddEXP 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00712

**Kamzar** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Kamzar.lua)

NPC candidates 82016

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Kamzar.lua#L6) enemies, allies, beauty, found, skins · question |

## I00713

**Keeper Bile** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Keeper_Bile.lua)

NPC candidates 82038

**Inputs** · hail / collect components \| interested

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Keeper_Bile.lua#L8) \[collect components\] · Bile, Keeper, Apprentice, Ranks, Kotiz, necromancer, components, deciphered, necromancy, correctly · request, greeting |
| event\_say · 9 | e.message:findi("collect components") or e.message:findi("interested") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Keeper_Bile.lua#L10) Hmm, overscribed, sabertooth, following, scorpion, brittle · request, trade |
| event\_trade · 16 | Brittle Iksar Skull #12739 + Brittle Iksar Skull #12739 + Large Scorpion Pincer #12659 + Sabertooth Cub Canine #12426 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Keeper_Bile.lua#L17) Work, creatures, surely, spell, hold, vile · variable • SummonItem pool Spell: Cavorting Bones #15338 \| Spell: Clinging Darkness #15344 \| Spell: Coldlight #15339 \| Spell: Disease Cloud #15340 \| Spell: Endure Cold #15225 \| Spell: Fear #15229 \| Spell: Grim Aura #15346 \| Spell: Leering Corpse #15491 \| Spell: Lifespike #15502 \| Spell: Lifetap #15341 \| Spell: Locate Corpse #15342 \| Spell: • Faction Brood of Kotiz #443 5 • Faction Legion of Cabilis #441 1 • AddEXP 10 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00714

**Keeper Pain** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Keeper_Pain.lua)

NPC candidates 82034

**Inputs** · hail / wand of pain

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Keeper_Pain.lua#L7) adventurer, knowledge, powerful, scribed, welcome · greeting, question |
| event\_say · 8 | e.message:findi("wand of pain") | [L9 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Keeper_Pain.lua#L9) Revenant, Vytrix, precious, monocle, sharply, borrow, season · question |
| event\_trade · 15 | Wand of Pain #12869 | [L16 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Keeper_Pain.lua#L16) Yoohoo, Fill, adventurer, cockatrice, components, researched, powerful · request, gratitude • AddEXP 100 • GiveCash 0, 0, 4, 0 • SummonItem Component Chest #17041 • Faction Brood of Kotiz #443 2 • Faction Legion of Cabilis #441 2 |
| event\_trade · 22 | Full Component Chest #12885 | [L23 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Keeper_Pain.lua#L23) exactly, wanted, spell • SummonItem Spell: Renew Bones #15444 • Faction Brood of Kotiz #443 2 • Faction Legion of Cabilis #441 2 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00715

**Keeper Rott** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Keeper_Rott.lua)

NPC candidates 82035

**Inputs** · hail / chosen occultist / additional mission / second two pages

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Keeper_Rott.lua#L7) distort, eyelids, bows, eyes, kept • [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Keeper_Rott.lua#L8) Keepers, Brood, Kotiz, available, deserving, stumbled, scribed, secrets · greeting |
| event\_say · 9 | e.message:findi("chosen occultist") | [L10 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Keeper_Rott.lua#L10) abjectly, kneels • [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Keeper_Rott.lua#L11) \[additional mission\] · Kyvix, Master, Since, additional, artifacts, direction, occultist, revenants · directions |
| event\_say · 12 | e.message:findi("additional mission") | [L13 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Keeper_Rott.lua#L13) scribbled, throws, grabs, notes, fist • [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Keeper_Rott.lua#L14) \[second two pages\] · While, Blast, assaulted, ventured, calling, drixies, escaped |
| event\_say · 15 | e.message:findi("second two pages") | [L16 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Keeper_Rott.lua#L16) Luckily, understand, language, spittle, begins, strike • [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Keeper_Rott.lua#L17) 3, 4, expedition, against, decided, explore, managed · directions |
| event\_trade · 23 | Illegible Note #12854 + Illegible Note #12855 + Illegible Note #12856 + Illegible Note #12857 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Keeper_Rott.lua#L24) Learn, necromancer, researched, increase, recently, strength · question • SummonItem Spell: Intensify Death #16426 • Faction Brood of Kotiz #443 3 • Faction Legion of Cabilis #441 3 • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00716

**Lybar** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Lybar.lua)

NPC candidates 82015

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Lybar.lua#L6) extinguish, hunger, flesh, place, seek · directions |

## I00717

**Marthor** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Marthor.lua)

NPC candidates 82048

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Marthor.lua#L4) Leave, meditating, breathes, drunken, hiccups, breath · standing, question |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00718

**Master Kyvix** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Master_Kyvix.lua)

NPC candidates 82041

**Inputs** · hail / new components / apprentice of the third rank / true mission / kor sha candlestick

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Master_Kyvix.lua#L7) \[New components\] · Quite, Things, New, components, collected, busy, done |
| event\_say · 6>8 | e.message:findi("hail") → player:HasItem(4264) | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Master_Kyvix.lua#L9) expecting, occultist, revenant, skullcap, candle · question |
| event\_say · 11 | e.message:findi("new components") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Master_Kyvix.lua#L12) \[apprentice of the third rank\] · apprentice, components, beyond, gates, third · directions |
| event\_say · 13 | e.message:findi("apprentice of the third rank") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Master_Kyvix.lua#L14) Dark, Binder, apprentice, heartsting, scalebone, brutling, choppers · request, gratitude • SummonItem Brood Sack #17024 |
| event\_say · 16 | e.message:findi("true mission") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Master_Kyvix.lua#L17) Nihilist, Ryx, Dark, Binder, Cap, disguised, mission, waiting, return, simple · request, directions • SummonItem Spectacle #12848 |
| event\_say · 19 | e.message:findi("kor sha candlestick") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Master_Kyvix.lua#L20) Stem, Sarnaks, Grype, East, Cabilis, candlestick, stolen, comes, foot · directions |
| event\_trade · 26 | Full Component Sack #12420 + Apprentice Skullcap - 3rd Rank #4262 | [L27 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Master_Kyvix.lua#L27) \[true mission\] · mission, fourth, skull, start, done · gratitude • AddEXP 200 • SummonItem Dark Binder Skullcap #4263 • Faction Legion of Cabilis #441 20 • Faction Brood of Kotiz #443 20 |
| event\_trade · 32 | Dusty Tome #55978 + Dark Binder Skullcap #4263 | [L33 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Master_Kyvix.lua#L33) \[Kor Sha Candlestick\] · Kor, Sha, Candlestick, fifth, skull, track, done, down · gratitude • AddEXP 200 • SummonItem Occultist Skullcap #4264 • GiveCash 0, 0, 5, 0 • Faction Legion of Cabilis #441 20 • Faction Brood of Kotiz #443 20 |
| event\_trade · 39 | Stem of Candlestick #12853 + Foot of Candlestick #12852 + Occultist Skullcap #4264 | [L40 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Master_Kyvix.lua#L40) disintegrates, another, candle, grabs, hands • [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Master_Kyvix.lua#L41) Revenant, Harbinger, welcome, awaits, seeks, done · greeting · variable • AddEXP 200 • SummonItem Revenant Skullcap #4265 • Faction Legion of Cabilis #441 20 • Faction Brood of Kotiz #443 20 • GiveCash 0, 0, 6, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00719

**Master Rixiz** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Master_Rixiz.lua)

NPC candidates 82042

**Inputs** · hail / third rank skullcap / bidding of the tower / embalming fluid

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Master_Rixiz.lua#L7) \[third rank skullcap\] · Brood, Kotiz, skullcap, grounds, belong, leave, third · standing |
| event\_say · 8 | e.message:findi("third rank skullcap") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Master_Rixiz.lua#L9) \[bidding of the tower\] · apprentice, skullcap, bidding, second, offer |
| event\_say · 10 | e.message:findi("bidding of the tower") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Master_Rixiz.lua#L11) \[embalming fluid\] · Within, Lake, Ill, Omen, embalming, combined, skullcap, canopic, quickly · request, directions • [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Master_Rixiz.lua#L13) apprentice, preserved, skullcap, circle, raider • SummonItem Brood Canopic #17023 |
| event\_say · 14 | e.message:findi("embalming fluid") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Master_Rixiz.lua#L15) Embalming, brewing, created, grounds, process, drink |
| event\_trade · 21 | Preserved Sarnak Brain #12411 + Apprentice Skullcap - 2nd Rank #4261 | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Master_Rixiz.lua#L22) apprentice, skullcap, final, done • AddEXP 150 • Faction Legion of Cabilis #441 20 • Faction Brood of Kotiz #443 20 • SummonItem Apprentice Skullcap - 3rd Rank #4262 • GiveCash 0, 0, 10, 0 |
| event\_trade · 28 | Illegible Note: Boots #14794 | [L29 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Master_Rixiz.lua#L29) astonishment, reading, stares, lines, looks • [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Master_Rixiz.lua#L30) Brothers, Fine, Frontier, Mountains, Invade, necromancers, troublesome, broodlings, confidence, interested · request, hunt, question |
| event\_trade · 31 | Snaorf's Medallion #14810 + Fire Emerald #10033 + Fire Emerald #10033 | [L32 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Master_Rixiz.lua#L32) reference, done · gratitude • SummonItem Glosk's Reference: Boots #14813 • AddEXP 10000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00720

**Master Xydoz** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Master_Xydoz.lua)

NPC candidates 82043

**Inputs** · hail / apprentice / sarnak / second rank skullcap / faded tapestry / adept at tailoring

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Master_Xydoz.lua#L7) \[apprentice skullcap\] · apprentice, required, skullcap, within, tower · directions, question |
| event\_say · 8 | e.message:findi("apprentice") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Master_Xydoz.lua#L9) \[apprentice skullcap / sarnak\] · Brood, Kotiz, experiments, apprentice, hatchlings, required, skullcap · request |
| event\_say · 10 | e.message:findi("sarnak") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Master_Xydoz.lua#L11) Sarnak, information, librarian, loudly, within, found · directions, question |
| event\_say · 12 | e.message:findi("second rank skullcap") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Master_Xydoz.lua#L13) \[faded tapestry\] · Looking, prepared, skullcap, tapestry, further, second · directions, question |
| event\_say · 14 | e.message:findi("faded tapestry") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Master_Xydoz.lua#L15) \[adept at tailoring\] · Sarnak, necromancer, hatchlings, scampered, tailoring, dwelling · directions |
| event\_say · 16 | e.message:findi("adept at tailoring") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Master_Xydoz.lua#L17) Brood, Torn, Ripped, rewarded, skullcap, tapestry, assist, member · request, directions, trade |
| event\_trade · 23 | Sarnak Hatchling Brain #12408 + Sarnak Hatchling Brain #12408 + Sarnak Hatchling Brain #12408 + Sarnak Hatchling Brain #12408 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Master_Xydoz.lua#L24) \[second rank skullcap\] · Wear, Someday, necromancer, apprentice, addition, skullcap, circle • AddEXP 100 • Faction Legion of Cabilis #441 20 • Faction Brood of Kotiz #443 20 • SummonItem Apprentice Skullcap - 1st Rank #4260 |
| event\_trade · 29 | Apprentice Skullcap - 1st Rank #4260 + Mended Tapestry #18208 | [L30 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Master_Xydoz.lua#L30) apprentice, importance, skullcap, tapestry, ancient · gratitude • AddEXP 120 • Faction Legion of Cabilis #441 20 • Faction Brood of Kotiz #443 20 • SummonItem Apprentice Skullcap - 2nd Rank #4261 |
| event\_trade · 35 | Illegible Note: Greaves #14793 | [L36 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Master_Xydoz.lua#L36) Without, snatches, looking, growls, hisses, anger • [L37 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Master_Xydoz.lua#L37) Lake, confidence, centuries, continues, disbelief, libraries · request, question |
| event\_trade · 38 | Iron Bound Tome #14811 + Star Ruby #10032 + Star Ruby #10032 | [L39 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Master_Xydoz.lua#L39) done · gratitude • SummonItem Glosk's Reference: Greaves #14831 • AddEXP 10000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00721

**Mohin** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Mohin.lua)

NPC candidates 82014

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Mohin.lua#L6) memories, trapped, forged, weapon, within |

## I00722

**Nihilist Yeegarn** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Nihilist_Yeegarn.lua)

NPC candidates 82027

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Nihilist_Yeegarn.lua#L6) Looking, scribed, houses, guild, tomes, visit · directions, question |

## I00723

**Nihilist Zeegarn** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Nihilist_Zeegarn.lua)

NPC candidates 82026

**Inputs** · hail / yes / no

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Nihilist_Zeegarn.lua#L7) Mind, Cabilis, Crusaders, Greenmist, Drape, Brood, sentenced, entering, mischief, tolerate, warnings · question |
| event\_say · 8 | e.message:findi("yes") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Nihilist_Zeegarn.lua#L9) Cazic, Thule, cazic-thule, entering, walls, keep |
| event\_say · 10 | e.message:findi("no") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Nihilist_Zeegarn.lua#L11) Nihilist, Toilmaster, Read, Cazic, Thule, unacceptable, cazic-thule, disbelief, granted, praise · request, question • SummonItem Ragged Book #18271 |
| event\_trade · 18 | Rites of Exoneration #18272 + Filled Penance Bag #24770 | [L19 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Nihilist_Zeegarn.lua#L19) thinking, return, gives, takes, item · request • [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Nihilist_Zeegarn.lua#L20) Lucky, Praise, Cazic, Thule, cazic-thule, chance, earned, second · gratitude • SummonItem Drape of the Brood #12407 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00742

**player** · shared, empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/player.lua)

Empty file. No dialogue inferred.

## I00724

**Sartar the Unrivaled** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Sartar_the_Unrivaled.lua)

NPC candidates 82046

**Inputs** · Hail / What realm of heroes / What dark lord of fear / What past / What tales / What two masters / What truth / What visits / How did you defeat both masters / What rise to power / What tribe / What coin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Sartar_the_Unrivaled.lua#L6) \[Realm of Heroes\] · Sartar, Cazic, Thule, Realm, Heroes, cazic-thule, defeating, scoundrel, versatile, removing · greeting · variable |
| event\_say · 7 | e.message:findi("What realm of heroes") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Sartar_the_Unrivaled.lua#L8) \[dark lord of Fear\] · Realm, Heroes, Cazic, Thule, Fear, cazic-thule, discipline, eventually, performed, paradise · request |
| event\_say · 9 | e.message:findi("What dark lord of fear") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Sartar_the_Unrivaled.lua#L10) \[past\] · Cazic, Thule, appropriately, cazic-thule, attention, beginning, rewarding · directions, gratitude, greeting |
| event\_say · 11 | e.message:findi("What past") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Sartar_the_Unrivaled.lua#L12) \[tales\] · Cazic, Thule, Simply, Still, philosophers, cazic-thule, interested, particular, personally · gratitude, standing |
| event\_say · 13 | e.message:findi("What tales") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Sartar_the_Unrivaled.lua#L14) \[two masters\] · New, Sebilis, Emerald, Jungle, superiority, wilderness, beginning, different, testament |
| event\_say · 15 | e.message:findi("What two masters") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Sartar_the_Unrivaled.lua#L16) \[truth\] · eventually, existence, important, receiving, pleasure |
| event\_say · 17 | e.message:findi("What truth") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Sartar_the_Unrivaled.lua#L18) \[visits\] · However, Indeed, Yet, automatic, challenge, continued, perfected, switching · trade |
| event\_say · 19 | e.message:findi("What visits") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Sartar_the_Unrivaled.lua#L20) \[defeat both masters\] · perspective, duplicity, knowledge, afforded, revealed · hunt, directions |
| event\_say · 21 | e.message:findi("How did you defeat both masters") | [L22 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Sartar_the_Unrivaled.lua#L22) \[rise to power\] · Defeat, beginning, momentary, defeated, remember, switched · hunt |
| event\_say · 23 | e.message:findi("What rise to power") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Sartar_the_Unrivaled.lua#L24) \[tribe\] · Through, destruction, ascension, knowledge, defeated, eventual · directions |
| event\_say · 25 | e.message:findi("What tribe") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Sartar_the_Unrivaled.lua#L26) Indeed, Soon, Often, Fortunately, Leave, successful, followers, forgotten, millennia, powerful · directions, standing · variable |
| event\_say · 27 | e.message:findi("What coin") | [L28 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Sartar_the_Unrivaled.lua#L28) Occasionally, individual, becoming, rewarded, perform, servant · request, gratitude, trade, standing |

## I00725

**Trooper Dagnav** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Trooper_Dagnav.lua)

NPC candidates 82018

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Trooper_Dagnav.lua#L6) Blast, frequent, frogloks, invaders, goblins, outpost |

## I00726

**Trooper Eglo** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Trooper_Eglo.lua)

NPC candidates 82033

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Trooper_Eglo.lua#L6) Cabilis, fisherman, catching, teeming, waters, heavy · trade |

## I00727

**Trooper Egrephit** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Trooper_Egrephit.lua)

NPC candidates 82029

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Trooper_Egrephit.lua#L6) Trooper, Egrephit, Keeping, Quite, broodlings, leave, rhyme, weave, game · standing, question |

## I00728

**Trooper Gegren** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Trooper_Gegren.lua)

NPC candidates 82025

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Trooper_Gegren.lua#L6) Tower, Death, unfortunate, approach, summoned, brother, rebirth · conflict |

## I00729

**Trooper Gryfkyz** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Trooper_Gryfkyz.lua)

NPC candidates 82023

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Trooper_Gryfkyz.lua#L6) Looking, Gauntlet, challenging, combatant, waiting, within, duel · question |

## I00730

**Trooper Hylpik** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Trooper_Hylpik.lua)

NPC candidates 82028

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Trooper_Hylpik.lua#L6) Block, encumbered, visit · directions |

## I00731

**Trooper Moggoz** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Trooper_Moggoz.lua)

NPC candidates 82020

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Trooper_Moggoz.lua#L6) Dreadlands, Green, Death, treasures, stories, valley, within, arose · conflict |

## I00732

**Trooper Ogmire** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Trooper_Ogmire.lua)

NPC candidates 82022

**Inputs** · hail / sign the restraining order \| sign this restraining order

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Trooper_Ogmire.lua#L7) Looking, Temple, Terror, hierophants, services, citizen, healing, seek · directions, greeting, question |
| event\_say · 8 | e.message:findi("sign the restraining order") or e.message:findi("sign this restraining order") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Trooper_Ogmire.lua#L9) Hand, eventually, legion, wicked, order, knew · request |
| event\_trade · 15 | Legion Order #18245 | [L16 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Trooper_Ogmire.lua#L16) hands, order, signs • SummonItem Legion Order #18246 • AddEXP 200 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00733

**Trooper Ozlot** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Trooper_Ozlot.lua)

NPC candidates 82032

**Inputs** · hail / sign the restraining order \| sign this restraining order

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Trooper_Ozlot.lua#L7) training, troopers, citizen, emperor, revelry · greeting |
| event\_say · 8 | e.message:findi("sign the restraining order") or e.message:findi("sign this restraining order") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Trooper_Ozlot.lua#L9) sabertooth, believe, canines, kitten, legion · request, hunt |
| event\_trade · 15 | Legion Order #18246 + Sabertooth Kitten Canine #12670 + Sabertooth Kitten Canine #12670 | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Trooper_Ozlot.lua#L16) suppose, finish, legion, leave, order · standing • SummonItem Legion Order #18247 • Faction Legion of Cabilis #441 5 • Faction Cabilis Residents #440 5 • Faction Scaled Mystics #445 5 • Faction Crusaders of Greenmist #442 5 • Faction Swift Tails #444 5 • AddEXP 800 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00734

**Trooper Ryzee** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Trooper_Ryzee.lua)

NPC candidates 82030

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Trooper_Ryzee.lua#L6) Brood, Kotiz, Cabilis, merchants, searching, trinkets, suggest, beyond |

## I00735

**Trooper Shyzin** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Trooper_Shyzin.lua)

NPC candidates 82021

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Trooper_Shyzin.lua#L6) Cabilis, crusaders, troopers, welcomed, healing, patrols |

## I00736

**Trooper Tygar** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Trooper_Tygar.lua)

NPC candidates 82031

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Trooper_Tygar.lua#L6) Can't, Tink, Babble, Temple, Terror, converse, suggest, tavern, duty, near · question |

## I00737

**Trooper Xaxxot** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Trooper_Xaxxot.lua)

NPC candidates 82024

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Trooper_Xaxxot.lua#L6) Kunark, extractor, purchase, expects, venture, lizard |

## I00738

**Trooper Yegmesh** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Trooper_Yegmesh.lua)

NPC candidates 82019

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("Hail") | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Trooper_Yegmesh.lua#L6) Giant, Overthere, stingers, inhabit, tactics, babble, flames · question |

## I00739

**Yzilimn Pxikn** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Yzilimn_Pxikn.lua)

NPC candidates 82047

**Inputs** · hail / information / deal with / work / more / interesting ore

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | level \>= 15 → e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Yzilimn_Pxikn.lua#L7) \[information information\] · Wayfarers, Brotherhood, Because, information, familiar, trust · directions, standing, question · variable • [L7 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Yzilimn_Pxikn.lua#L7) information |
| event\_say · 5>8 | level \>= 15 → e.message:findi("information") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Yzilimn_Pxikn.lua#L9) \[deal with deal with\] · Wayfarers, Brotherhood, You'd, assignments, information, adventures, particular, gratitude · request · variable • [L9 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Yzilimn_Pxikn.lua#L9) deal |
| event\_say · 5>10 | level \>= 15 → e.message:findi("deal with") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Yzilimn_Pxikn.lua#L11) \[work work\] · Wayfarers, Brotherhood, Others, adventurers, information, interesting, potentially, recruiting · directions, standing · variable • [L11 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Yzilimn_Pxikn.lua#L11) work |
| event\_say · 5>12 | level \>= 15 → e.message:findi("work") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Yzilimn_Pxikn.lua#L13) \[more more\] · Wayfarers, Brotherhood, Favor, Journal, adventures, adventure, increases, treasures, wonderful · variable • [L13 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Yzilimn_Pxikn.lua#L13) See source |
| event\_say · 5>14 | level \>= 15 → e.message:findi("more") | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Yzilimn_Pxikn.lua#L15) \[interesting ore interesting ore\] · Wayfarers, Brotherhood, Farstone, Magic, adventurers, interesting, transport, another, lately · variable • [L15 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Yzilimn_Pxikn.lua#L15) interesting |
| event\_say · 5>16 | level \>= 15 → e.message:findi("interesting ore") | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Yzilimn_Pxikn.lua#L17) Morden, Rasp, Suddenly, While, Selephra, Giztral, Barstre, Songweaver, Vual, Stoutest, Teria, Grinntli, Ruanya, Windleaf · warning |
| event\_say · 5>16>18 | level \>= 15 → e.message:findi("interesting ore") → qglobals.Wayfarer == nil | [L19 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Yzilimn_Pxikn.lua#L19) adventurer, completed, becoming, toward, done · gratitude • set\_global "Wayfarer", "1", 5, "F" |
| event\_say · 23 | otherwise | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/cabwest/Yzilimn_Pxikn.lua#L24) Wayfarers, Brotherhood, experience, courage, afraid, coming, pursue |
| event\_trade · - | — | return\_items NPC, player, e.trade |


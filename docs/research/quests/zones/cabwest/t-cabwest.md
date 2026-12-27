# Cabilis West · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a mortician](#t00440) · [an Iksar hermit](#t00441) · [Gryzil](#t00407) · [Harbinger Glosk](#t00408) · [Izarod Fristan](#t00409) · [Jaxxtz](#t00410) · [Jondin](#t00411) · [Kamzar](#t00412) · [Keeper Bile](#t00413) · [Keeper Pain](#t00414) · [Keeper Rott](#t00415) · [Lybar](#t00416) · [Marthor](#t00417) · [Master Kyvix](#t00418) · [Master Rixiz](#t00419) · [Master Xydoz](#t00420) · [Mohin](#t00421) · [Nihilist Yeegarn](#t00422) · [Nihilist Zeegarn](#t00423) · [Sartar the Unrivaled](#t00424) · [Trooper Dagnav](#t00425) · [Trooper Eglo](#t00426) · [Trooper Egrephit](#t00427) · [Trooper Gegren](#t00428) · [Trooper Gryfkyz](#t00429) · [Trooper Hylpik](#t00430) · [Trooper Moggoz](#t00431) · [Trooper Neozite](#t00432) · [Trooper Ogmire](#t00433) · [Trooper Ozlot](#t00434) · [Trooper Ryzee](#t00435) · [Trooper Shyzin](#t00436) · [Trooper Tygar](#t00437) · [Trooper Xaxxot](#t00438) · [Trooper Yegmesh](#t00439)

## T00440

**a mortician** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/a_mortician.lua)

NPC candidates 82012

**Inputs** · hail / mortar and pestle / who.\* king / tower of death

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/a_mortician.lua#L5) overcome, thousand, corpses, sockets, desire · question |
| event\_say · 6 | e.message:findi("mortar and pestle") | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/a_mortician.lua#L7) indicating, throughout, dismissal, grotesque, material • SummonCursorItem Grotesque Mortar and Pestle #17092 |
| event\_say · 9 | e.message:findi("who.\* king") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/a_mortician.lua#L10) Sss, Emperor, Vekin, Iksar, Empire, Old, Sebilis, Trakanon, reclaim, restore, mighty, glory, head · hunt, greeting |
| event\_say · 11 | e.message:findi("tower of death") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/a_mortician.lua#L12) Brood, Kotiz, Its, experiments, laboratory, creatures, multitude, secluded · greeting, conflict |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00441

**an Iksar hermit** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/an_Iksar_hermit.lua)

NPC candidates 82040

**Inputs** · hail / great sorcerer

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/an_Iksar_hermit.lua#L3) \[great sorcerer\] · sorcerer, covered, looks, left, seek · directions |
| event\_say · 4>5 | e.message:findi("great sorcerer") → player:GetFactionValue(NPC) \>= 300 | [L6 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/an_Iksar_hermit.lua#L6) Insert, Sorcerer's, Skullcap, knowledge, complete, flaxen, handle, return · request • SummonCursorItem A Flaxen Hilt #17195 |
| event\_say · 4>8 | e.message:findi("great sorcerer") → otherwise | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/an_Iksar_hermit.lua#L9) Greatness, comes, deeds, work |
| event\_trade · - | — | [L16 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/an_Iksar_hermit.lua#L16) complete, required, asked, rest |
| event\_trade · 18 | Barbed Scaled Whip #12886 + Sorcerer Skullcap #4266 | [L19 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/an_Iksar_hermit.lua#L19) Within, necromancer, formidable, brilliant, skullcap, vanishes · gratitude • QuestReward Necromancer Skullcap #4267 · XP 10000 · coin 0c 0s 0g 0p • Faction Brood of Kotiz #443 15 • Faction Legion of Cabilis #441 5 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00407

**Gryzil** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Gryzil.lua)

NPC candidates 82013

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Gryzil.lua#L3) Looking, Gauntlet, challenging, combatant, waiting, within, duel · question |

## T00408

**Harbinger Glosk** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Harbinger_Glosk.lua)

NPC candidates 82044

**Inputs** · hail / keepers grotto / new revenant / four missing gems / forge of dalnir

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Harbinger_Glosk.lua#L3) interrupt, chanting, reason, halts, small · question |
| event\_say · 4 | e.message:findi("keepers grotto") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Harbinger_Glosk.lua#L5) Keepers, Grotto, Gauntlet, called, circle, scribe, spells, arena · directions |
| event\_say · 6>7 | e.message:findi("new revenant") → player:GetFactionValue(NPC) \>= 200 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Harbinger_Glosk.lua#L8) \[Four Missing Gems / Grand Forge of Dalnir\] · Four, Missing, Gems, Quest, Grand, Forge, Dalnir, Within, Sceptre, Revenant, Skullcap, incomplete, combine, command · request, directions • SummonCursorItem Unfinished Sceptre #12873 |
| event\_say · 6>10 | e.message:findi("new revenant") → player:GetFactionValue(NPC) \>= 0 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Harbinger_Glosk.lua#L11) Brood, Kotiz, devotion, discuss, things, shown |
| event\_say · 6>12 | e.message:findi("new revenant") → otherwise | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Harbinger_Glosk.lua#L13) Brood, Kotiz, Begone, simpleton, blood, speak, ally, boil · directions, standing, conflict |
| event\_say · 15>16 | e.message:findi("four missing gems") → player:GetFactionValue(NPC) \>= 200 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Harbinger_Glosk.lua#L17) Eye, Rokgus, Gem, Yet, Heart, Torsis, Crown, Jewel, Ganak, missing, sceptre, gems |
| event\_say · 15>18 | e.message:findi("four missing gems") → player:GetFactionValue(NPC) \>= 0 | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Harbinger_Glosk.lua#L19) Brood, Kotiz, devotion, discuss, things, shown |
| event\_say · 15>20 | e.message:findi("four missing gems") → otherwise | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Harbinger_Glosk.lua#L21) Brood, Kotiz, Begone, simpleton, blood, speak, ally, boil · directions, standing, conflict |
| event\_say · 23>24 | e.message:findi("forge of dalnir") → player:GetFactionValue(NPC) \>= 200 | [L25 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Harbinger_Glosk.lua#L25) Haggle, Baron, Dalnir, scratches, ancients, belonged, tolerate, ancient |
| event\_say · 23>26 | e.message:findi("forge of dalnir") → player:GetFactionValue(NPC) \>= 0 | [L27 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Harbinger_Glosk.lua#L27) Brood, Kotiz, devotion, discuss, things, shown |
| event\_say · 23>28 | e.message:findi("forge of dalnir") → otherwise | [L29 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Harbinger_Glosk.lua#L29) Brood, Kotiz, Begone, simpleton, blood, speak, ally, boil · directions, standing, conflict |
| event\_trade · - | — | [L36 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Harbinger_Glosk.lua#L36) revenant, skullcap, sceptre, await, both |
| event\_trade · 38 | Guild Summons #18207 | [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Harbinger_Glosk.lua#L39) \[Keepers Grotto\] · Another, Brood, Kotiz, Through, Keepers, Grotto, Iksar, Xydoz, apprentice, knowledge, scholars, ancient, circles · directions • Faction Brood of Kotiz #443 100 • Faction Legion of Cabilis #441 25 • QuestReward Drape of the Brood #12407 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · 44 | player:GetFactionValue(NPC) \>= 100 and Sceptre of Emperor Vekin #12874 + Revenant Skullcap #4265 | [L45 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Harbinger_Glosk.lua#L45) Sorceror, adventures, sorcerers, treasured, presents, skullcap · variable • Faction Brood of Kotiz #443 10 • Faction Legion of Cabilis #441 2 • QuestReward Sorcerer Skullcap #4266 · XP 10000 · coin 0c 0s 0g 2p |
| event\_trade · 49 | ? #48037 | [L50 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Harbinger_Glosk.lua#L50) Death, Combine, reflection, container, essence, mineral, slumber · directions, conflict • QuestReward ? #48039 |
| event\_trade · 52 | Illegible Note: Boots #14794 | [L53 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Harbinger_Glosk.lua#L53) venomously, disturbed, important, hisses, hope • [L54 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Harbinger_Glosk.lua#L54) Show, Rixiz, necromancer, recovering, coughing, reading, violent • QuestReward Illegible Note: Boots #14794 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 56 | Illegible Note: Greaves #14793 | [L57 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Harbinger_Glosk.lua#L57) Xydoz, shuddering, irritated, obviously, continue, finished · request • [L58 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Harbinger_Glosk.lua#L58) carefully, watches, leave · standing • QuestReward Illegible Note: Greaves #14793 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00409

**Izarod Fristan** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Izarod_Fristan.lua)

NPC candidates 82005

**Inputs** · Hail / what scrolls?

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Izarod_Fristan.lua#L3) \[scrolls\] · knowledge, darkest, inhabit, minions, scrolls · directions, greeting, question · variable |
| event\_say · 4 | e.message:findi("what scrolls?") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Izarod_Fristan.lua#L5) Besides, convergence, defoliation, possession, successful, rewarded · request, directions |
| event\_trade · 13 | count \> 0 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Izarod_Fristan.lua#L15) Farewell, business, promised, gained, scroll, today • QuestReward pool Spell: Minion of Shadows #19297 \| Spell: Sacrifice #19421 \| Spell: Scent of Terris #19408 \| Spell: Shadowbond #19409 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00410

**Jaxxtz** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Jaxxtz.lua)

NPC candidates 82011

**Inputs** · Hail / Vagnar / Dragon kin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("Hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Jaxxtz.lua#L4) purchase, supplies, special, anyway, eleven · greeting, question · variable |
| event\_say · 2>5 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("Vagnar") and player:GetFaction(NPC) \< 6 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Jaxxtz.lua#L6) \[Dragon kin\] · Vagnar, Unless, Dragon, destruction, supposedly, someone, always, bought · question |
| event\_say · 2>7 | eq.is\_the\_shadows\_of\_luclin\_enabled() → e.message:findi("Dragon kin") and player:GetFaction(NPC) \< 6 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Jaxxtz.lua#L8) Sarnaks, intrusion, cleanse, secrets, needed, sarnak |
| event\_say · 10>11 | otherwise → e.message:findi("Hail") | [L12 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Jaxxtz.lua#L12) purchase, supplies, special, anyway, eleven · greeting, question · variable |

## T00411

**Jondin** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Jondin.lua)

NPC candidates 82017

**Inputs** · Hail / haggle baron / simple mission / fern flowers / bone chips

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("Hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Jondin.lua#L4) \[Haggle Baron / simple mission\] · Haggle, Baron, adventurer, reasonable, governed, yourself, mission · greeting |
| event\_say · 5 | e.message:findi("haggle baron") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Jondin.lua#L6) Haggle, Baron, Klok, Dun, Ree, Tower, Death, Harbinger, Eator, forbidden, merchants, business, governed, powerful · conflict |
| event\_say · 7 | e.message:findi("simple mission") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Jondin.lua#L8) \[collect fern flowers / gather bone chips\] · appreciate, assistance, alchemist, presently, actually · request, gratitude |
| event\_say · 9 | e.message:findi("fern flowers") | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Jondin.lua#L10) \[flower pouch\] · Outside, Collect, carnivorous, question, combine, flowers, flower · request, gratitude • SummonCursorItem Fern Flower Pouch #17025 |
| event\_say · 12 | e.message:findi("bone chips") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Jondin.lua#L13) skeletons, decaying, alchemy, combine, granite · request, directions |
| event\_trade · 19 | Bone Granite Powder #12442 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Jondin.lua#L20) reward, done · gratitude • Faction Brood of Kotiz #443 1 • Faction Legion of Cabilis #441 1 |
| event\_trade · 19>23 | Bone Granite Powder #12442 → math.random(100) \< 35 | QuestReward Kromdul Toothpick #12443 · XP 0 · coin 0c 0s 0g 0p |

## T00412

**Kamzar** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Kamzar.lua)

NPC candidates 82016

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Kamzar.lua#L3) enemies, allies, beauty, found, skins · question |

## T00413

**Keeper Bile** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Keeper_Bile.lua)

NPC candidates 82038

**Inputs** · hail / collect components

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Keeper_Bile.lua#L3) \[collect components.\] · Bile, Keeper, Apprentice, Ranks, Kotiz, Conduct, necromancer, components, deciphered, necromancy, correctly · request, greeting |
| event\_say · 4>5 | e.message:findi("collect components") → player:GetFactionValue(NPC) \>= 100 | [L6 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Keeper_Bile.lua#L6) Hmm, overscribed, sabertooth, following, scorpion, tattered · request, trade |
| event\_say · 4>7 | e.message:findi("collect components") → player:GetFactionValue(NPC) \>= 0 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Keeper_Bile.lua#L8) Iksar, anything, resident |
| event\_say · 4>9 | e.message:findi("collect components") → otherwise | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Keeper_Bile.lua#L10) Iksar, Away, anything, resident, yourself, dead · directions, standing |
| event\_trade · 18 | player:GetFactionValue(NPC) \>= 100 and Brittle Iksar Skull #12739 + Brittle Iksar Skull #12739 + Large Scorpion Pincer #12659 + Sabertooth Cub Canine #12426 | [L19 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Keeper_Bile.lua#L19) components, reaches, testing, always, nearby · gratitude • Faction Brood of Kotiz #443 2 • Faction Legion of Cabilis #441 1 • QuestReward pool Spell: Cavorting Bones #15338 \| Spell: Clinging Darkness #15344 \| Spell: Coldlight #15339 \| Spell: Disease Cloud #15340 \| Spell: Endure Cold #15225 \| Spell: Fear #15229 \| Spell: Grim Aura #15346 \| Spell: Leering Corpse #15491 \| Spell: Lifespike #15502 \| Spell: Lifetap #15341 \| Spell: Locate Corpse #15342 \| Spell: |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00414

**Keeper Pain** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Keeper_Pain.lua)

NPC candidates 82034

**Inputs** · hail / wand of pain

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Keeper_Pain.lua#L3) adventurer, knowledge, powerful, scribed, welcome · greeting, question |
| event\_say · 4>5 | e.message:findi("wand of pain") → player:GetFactionValue(NPC) \>= 100 | [L6 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Keeper_Pain.lua#L6) Revenant, Vytrix, precious, monocle, sharply, borrow, season · question |
| event\_say · 4>7 | e.message:findi("wand of pain") → player:GetFactionValue(NPC) \>= 0 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Keeper_Pain.lua#L8) Iksar, anything, resident |
| event\_say · 4>9 | e.message:findi("wand of pain") → otherwise | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Keeper_Pain.lua#L10) Iksar, Away, anything, resident, yourself, dead · directions, standing |
| event\_trade · 17 | player:GetFactionValue(NPC) \>= 100 and Wand of Pain #12869 | [L18 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Keeper_Pain.lua#L18) Yoohoo, Fill, adventurer, cockatrice, components, researched, powerful · request, gratitude • Faction Brood of Kotiz #443 5 • Faction Legion of Cabilis #441 1 • QuestReward Component Chest #17041 · XP 100 · coin 0c 0s math.random(5)g 0p |
| event\_trade · 22 | player:GetFactionValue(NPC) \>= 100 and Full Component Chest #12885 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Keeper_Pain.lua#L23) exactly, wanted, spell • Faction Brood of Kotiz #443 5 • Faction Legion of Cabilis #441 1 • QuestReward Spell: Renew Bones #15444 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00415

**Keeper Rott** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Keeper_Rott.lua)

NPC candidates 82035

**Inputs** · hail / chosen occultist / additional mission / second two pages

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Keeper_Rott.lua#L3) Keepers, Brood, Kotiz, available, deserving, stumbled, distort, eyelids · greeting |
| event\_say · 4>5 | e.message:findi("chosen occultist") → player:GetFactionValue(NPC) \>= 100 | [L6 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Keeper_Rott.lua#L6) \[additional mission\] · Kyvix, Master, Since, additional, artifacts, direction, occultist, revenants · directions |
| event\_say · 4>7 | e.message:findi("chosen occultist") → player:GetFactionValue(NPC) \>= 0 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Keeper_Rott.lua#L8) Brood, Kotiz, devotion, discuss, things, shown |
| event\_say · 4>9 | e.message:findi("chosen occultist") → otherwise | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Keeper_Rott.lua#L10) Brood, Kotiz, Begone, simpleton, blood, speak, ally, boil · directions, standing, conflict |
| event\_say · 12>13 | e.message:findi("additional mission") → player:GetFactionValue(NPC) \>= 100 | [L14 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Keeper_Rott.lua#L14) \[second two pages\] · While, Blast, assaulted, scribbled, ventured, calling, drixies |
| event\_say · 12>15 | e.message:findi("additional mission") → player:GetFactionValue(NPC) \>= 0 | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Keeper_Rott.lua#L16) Brood, Kotiz, devotion, discuss, things, shown |
| event\_say · 12>17 | e.message:findi("additional mission") → otherwise | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Keeper_Rott.lua#L18) Brood, Kotiz, Begone, simpleton, blood, speak, ally, boil · directions, standing, conflict |
| event\_say · 20>21 | e.message:findi("second two pages") → player:GetFactionValue(NPC) \>= 100 | [L22 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Keeper_Rott.lua#L22) Luckily, 3, 4, expedition, understand, language, against, decided · directions |
| event\_say · 20>23 | e.message:findi("second two pages") → player:GetFactionValue(NPC) \>= 0 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Keeper_Rott.lua#L24) Brood, Kotiz, devotion, discuss, things, shown |
| event\_say · 20>25 | e.message:findi("second two pages") → otherwise | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Keeper_Rott.lua#L26) Brood, Kotiz, Begone, simpleton, blood, speak, ally, boil · directions, standing, conflict |
| event\_trade · - | — | [L33 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Keeper_Rott.lua#L33) expecting, myself, pages, four · directions, question |
| event\_trade · 35 | player:GetFactionValue(NPC) \>= 100 and An Illegible Note #12854 + An Illegible Note #12855 + An Illegible Note #12856 + An Illegible Note #12857 | [L36 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Keeper_Rott.lua#L36) Learn, necromancer, researched, increase, recently, strength · question • Faction Brood of Kotiz #443 3 • Faction Legion of Cabilis #441 1 • QuestReward Spell: Intensify Death #16426 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00416

**Lybar** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Lybar.lua)

NPC candidates 82015

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Lybar.lua#L3) extinguish, hunger, flesh, place, seek · directions |

## T00417

**Marthor** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Marthor.lua)

NPC candidates 82048

**Inputs** · hail / master tynn \| Brew \| Brew1 / tynnonium \| Brew \| Brew2

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Marthor.lua#L6) Leave, meditating, breathes, drunken, hiccups, breath · standing, question |
| event\_say · 7 | e.message:findi("master tynn") and (qglobals\["Brew"\] ~= nil) and (qglobals\["Brew1"\] ~= nil) | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Marthor.lua#L8) \[Tynnonium Shackle\] · Supreme, Master, Tynn, Iksar, Tynnonium, Shackle, powerful, discuss, earned, origin, though · gratitude |
| event\_say · 9 | e.message:findi("tynnonium") and (qglobals\["Brew"\] ~= nil) and (qglobals\["Brew2"\] ~= nil) | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Marthor.lua#L10) Veltar, Tynn, Cabilis, Tynnonium, Shackle, traveled, rescued, torture, travels, return · request, directions |
| event\_trade · 16 | Trog Brew #8348 + Trog Brew #8348 + Trog Brew #8348 + Trog Brew #8348 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Marthor.lua#L17) \[Master Tynn\] · Master, Rinmark, Timorous, Deep, Anyhow, Whistling, Fists, Tynn, drunkard, favorite, mountain, doesn't, sitting · question • set\_global "Brew", "1", 1, "F" • set\_global "Brew1", "1", 1, "F" • set\_global "Brew2", "1", 1, "F" |
| event\_trade · 22 | Shackle of Tynnonium #4199 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Marthor.lua#L23) Tynnonium, Shackle, Gandan, Last, Howling, Stones, expedition, anyone, earned, close, fists · directions, gratitude, question • QuestReward Shackle of Tynnonium #4199 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00418

**Master Kyvix** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Master_Kyvix.lua)

NPC candidates 82041

**Inputs** · hail / New components / apprentice of the third rank / true mission / Kor Sha Candlestick

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Master_Kyvix.lua#L3) \[New components\] · Quite, Things, New, components, collected, busy, done |
| event\_say · 4 | e.message:findi("New components") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Master_Kyvix.lua#L5) \[apprentice of the third rank\] · apprentice, components, beyond, gates, third · directions |
| event\_say · 6>7 | e.message:findi("apprentice of the third rank") → player:GetFactionValue(NPC) \>= 100 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Master_Kyvix.lua#L8) Dark, Binder, apprentice, heartsting, scalebone, brutling, choppers · request, gratitude • SummonCursorItem Brood Sack #17024 |
| event\_say · 6>10 | e.message:findi("apprentice of the third rank") → player:GetFactionValue(NPC) \>= 0 | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Master_Kyvix.lua#L11) Brood, Kotiz, devotion, discuss, things, shown |
| event\_say · 6>12 | e.message:findi("apprentice of the third rank") → otherwise | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Master_Kyvix.lua#L13) Brood, Kotiz, Begone, simpleton, blood, speak, ally, boil · directions, standing, conflict |
| event\_say · 15>16 | e.message:findi("true mission") → player:GetFactionValue(NPC) \>= 100 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Master_Kyvix.lua#L17) Nihilist, Ryx, Dark, Binder, Cap, disguised, mission, waiting, return, simple · request, directions • SummonCursorItem A Spectacle #12848 |
| event\_say · 15>19 | e.message:findi("true mission") → player:GetFactionValue(NPC) \>= 0 | [L20 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Master_Kyvix.lua#L20) Brood, Kotiz, devotion, discuss, things, shown |
| event\_say · 15>21 | e.message:findi("true mission") → otherwise | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Master_Kyvix.lua#L22) Brood, Kotiz, Begone, simpleton, blood, speak, ally, boil · directions, standing, conflict |
| event\_say · 24 | e.message:findi("Kor Sha Candlestick") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Master_Kyvix.lua#L25) Stem, Sarnaks, Grype, East, Cabilis, candlestick, stolen, comes, foot · directions |
| event\_trade · - | — | [L31 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Master_Kyvix.lua#L31) apprentice, skullcap, circle, demand, third |
| event\_trade · - | — | [L32 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Master_Kyvix.lua#L32) expecting, occultist, revenant, skullcap, candle · question |
| event\_trade · 34 | player:GetFactionValue(NPC) \>= 100 and Full Component Sack #12420 + Apprentice Skullcap - 3rd Rank #4262 | [L35 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Master_Kyvix.lua#L35) \[true mission\] · Already, Dark, Binder, apprentice, performed, rewarded, skullcap, another • Faction Brood of Kotiz #443 10 • Faction Legion of Cabilis #441 2 • QuestReward Dark Binder Skullcap #4263 · XP 200 · coin 0c 0s math.random(15)g 0p |
| event\_trade · 39 | player:GetFactionValue(NPC) \>= 100 and A Journal #18065 + Dark Binder Skullcap #4263 | [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Master_Kyvix.lua#L40) \[the chosen occultist\] · Seeing, Keeper, Rott, delivered, occultist, scholars, welcome, chosen · request, greeting • Faction Brood of Kotiz #443 10 • Faction Legion of Cabilis #441 2 • QuestReward Occultist Skullcap #4264 · XP 200 · coin 0c 0s math.random(15)g 0p |
| event\_trade · 44 | player:GetFactionValue(NPC) \>= 100 and Stem of Candlestick #12853 + Foot of Candlestick #12852 + Occultist Skullcap #4264 | [L45 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Master_Kyvix.lua#L45) \[new revenant\] · Revenant, Harbinger, disintegrates, another, welcome, awaits, candle · greeting · variable • Faction Brood of Kotiz #443 20 • Faction Legion of Cabilis #441 5 • QuestReward Revenant Skullcap #4265 · XP 200 · coin 0c 0s math.random(15)g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00419

**Master Rixiz** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Master_Rixiz.lua)

NPC candidates 82042

**Inputs** · hail / third rank skullcap / bidding of the tower / embalming fluid

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Master_Rixiz.lua#L3) \[third rank skullcap\] · Brood, Kotiz, skullcap, grounds, belong, leave, third · standing |
| event\_say · 4>5 | e.message:findi("third rank skullcap") → player:GetFactionValue(NPC) \>= 100 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Master_Rixiz.lua#L6) \[bidding of the tower\] · apprentice, skullcap, bidding, second, offer |
| event\_say · 4>7 | e.message:findi("third rank skullcap") → player:GetFactionValue(NPC) \>= 0 | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Master_Rixiz.lua#L8) Brood, Kotiz, devotion, discuss, things, shown |
| event\_say · 4>9 | e.message:findi("third rank skullcap") → otherwise | [L10 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Master_Rixiz.lua#L10) Brood, Kotiz, Begone, simpleton, blood, speak, ally, boil · directions, standing, conflict |
| event\_say · 12>13 | e.message:findi("bidding of the tower") → player:GetFactionValue(NPC) \>= 100 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Master_Rixiz.lua#L14) \[embalming fluid\] · Within, Lake, Ill, Omen, embalming, combined, skullcap, canopic, quickly · request, directions • SummonCursorItem Brood Canopic #17023 |
| event\_say · 12>16 | e.message:findi("bidding of the tower") → player:GetFactionValue(NPC) \>= 0 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Master_Rixiz.lua#L17) Brood, Kotiz, devotion, discuss, things, shown |
| event\_say · 12>18 | e.message:findi("bidding of the tower") → otherwise | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Master_Rixiz.lua#L19) Brood, Kotiz, Begone, simpleton, blood, speak, ally, boil · directions, standing, conflict |
| event\_say · 21 | e.message:findi("embalming fluid") | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Master_Rixiz.lua#L22) Embalming, brewing, created, grounds, process, drink |
| event\_trade · - | — | [L28 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Master_Rixiz.lua#L28) apprentice, preserved, skullcap, circle, raider |
| event\_trade · - | — | [L29 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Master_Rixiz.lua#L29) everything, bothered, unless · request |
| event\_trade · 32 | player:GetFactionValue(NPC) \>= 100 and Preserved Sarnak Brain #12411 + Apprentice Skullcap - 2nd Rank #4261 | [L33 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Master_Rixiz.lua#L33) apprentice, skullcap, final, done • Faction Brood of Kotiz #443 10 • Faction Legion of Cabilis #441 2 • QuestReward Apprentice Skullcap - 3rd Rank #4262 · XP 150 · coin 0c 0s math.random(15)g 0p |
| event\_trade · 37 | Illegible Note: Boots #14794 | [L38 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Master_Rixiz.lua#L38) astonishment, reading, stares, lines, looks • [L39 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Master_Rixiz.lua#L39) Brothers, Fine, Frontier, Mountains, Invade, necromancers, troublesome, broodlings, confidence, interested · request, hunt, question |
| event\_trade · 40 | Snaorf's Medallion #14810 + Fire Emerald #10033 + Fire Emerald #10033 | [L41 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Master_Rixiz.lua#L41) reference, done · gratitude • QuestReward Glosk's Reference: Boots #14813 · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00420

**Master Xydoz** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Master_Xydoz.lua)

NPC candidates 82043

**Inputs** · hail / apprentice / sarnak / second rank skullcap / faded tapestry / kor sha / adept at tailoring

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 100 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Master_Xydoz.lua#L4) \[apprentice skullcap\] · apprentice, required, skullcap, within, tower · directions, question |
| event\_say · 2>5 | e.message:findi("hail") → player:GetFactionValue(NPC) \>= 0 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Master_Xydoz.lua#L6) Brood, Kotiz, devotion, discuss, things, shown |
| event\_say · 2>7 | e.message:findi("hail") → otherwise | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Master_Xydoz.lua#L8) Brood, Kotiz, Begone, simpleton, blood, speak, ally, boil · directions, standing, conflict |
| event\_say · 10 | e.message:findi("apprentice") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Master_Xydoz.lua#L11) \[apprentice skullcap / sarnak\] · Brood, Kotiz, experiments, apprentice, hatchlings, required, skullcap · request |
| event\_say · 12 | e.message:findi("sarnak") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Master_Xydoz.lua#L13) Sarnak, information, librarian, loudly, within, found · directions, question |
| event\_say · 14 | e.message:findi("second rank skullcap") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Master_Xydoz.lua#L15) \[faded tapestry\] · Looking, prepared, skullcap, tapestry, further, second · directions, question |
| event\_say · 16 | e.message:findi("faded tapestry") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Master_Xydoz.lua#L17) \[adept at tailoring\] · Sarnak, necromancer, hatchlings, scampered, tailoring, dwelling · directions |
| event\_say · 18 | e.message:findi("kor sha") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Master_Xydoz.lua#L19) Jondin, Kor, Sha, Iksar, concerning, laboratory, herbalist, questions, recorded |
| event\_say · 20>21 | e.message:findi("adept at tailoring") → player:GetFactionValue(NPC) \>= 100 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Master_Xydoz.lua#L22) Brood, Torn, Ripped, rewarded, skullcap, tapestry, assist, member · request, directions, trade |
| event\_say · 20>23 | e.message:findi("adept at tailoring") → player:GetFactionValue(NPC) \>= 0 | [L24 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Master_Xydoz.lua#L24) Brood, Kotiz, devotion, discuss, things, shown |
| event\_say · 20>25 | e.message:findi("adept at tailoring") → otherwise | [L26 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Master_Xydoz.lua#L26) Brood, Kotiz, Begone, simpleton, blood, speak, ally, boil · directions, standing, conflict |
| event\_trade · - | — | [L35 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Master_Xydoz.lua#L35) apprentice, tapestry, circle, mended, reward · gratitude |
| event\_trade · - | — | [L36 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Master_Xydoz.lua#L36) Two, bother, rubies, unless, asked, grunt |
| event\_trade · - | — | [L37 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Master_Xydoz.lua#L37) apprentice, experiment, skullcap, require, brains |
| event\_trade · 39 | player:GetFactionValue(NPC) \>= 100 and Sarnak Hatchling Brain #12408 + Sarnak Hatchling Brain #12408 + Sarnak Hatchling Brain #12408 + Sarnak Hatchling Brain #12408 | [L40 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Master_Xydoz.lua#L40) \[second rank skullcap\] · Wear, Someday, necromancer, apprentice, addition, skullcap, circle • Faction Brood of Kotiz #443 2 • Faction Legion of Cabilis #441 1 • QuestReward Apprentice Skullcap - 1st Rank #4260 · XP 100 · coin 0c 0s 0g 0p |
| event\_trade · 44 | player:GetFactionValue(NPC) \>= 100 and Apprentice Skullcap - 1st Rank #4260 + Mended Tapestry #18208 | [L45 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Master_Xydoz.lua#L45) apprentice, importance, skullcap, tapestry, ancient · gratitude · variable • Faction Brood of Kotiz #443 10 • Faction Legion of Cabilis #441 2 • QuestReward Apprentice Skullcap - 2nd Rank #4261 · XP 120 · coin 0c 0s 0g 0p |
| event\_trade · 49 | Illegible Note: Greaves #14793 | [L50 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Master_Xydoz.lua#L50) Without, snatches, looking, growls, hisses, anger • [L51 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Master_Xydoz.lua#L51) Lake, confidence, centuries, continues, disbelief, libraries · request, question |
| event\_trade · 52 | Iron Bound Tome #14811 + Star Ruby #10032 + Star Ruby #10032 | [L53 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Master_Xydoz.lua#L53) done · gratitude • QuestReward Glosk's Reference: Greaves #14831 · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00421

**Mohin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Mohin.lua)

NPC candidates 82014

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Mohin.lua#L3) memories, trapped, forged, weapon, within |

## T00422

**Nihilist Yeegarn** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Nihilist_Yeegarn.lua)

NPC candidates 82027

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Nihilist_Yeegarn.lua#L3) Looking, scribed, houses, guild, tomes, visit · directions, question |

## T00423

**Nihilist Zeegarn** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Nihilist_Zeegarn.lua)

NPC candidates 82026

**Inputs** · hail / yes / no

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Nihilist_Zeegarn.lua#L5) Mind, Cabilis, Crusaders, Greenmist, Drape, Brood, sentenced, entering, mischief, tolerate, warnings · question |
| event\_say · 6 | e.message:findi("yes") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Nihilist_Zeegarn.lua#L7) Cazic, Thule, cazic-thule, entering, walls, keep |
| event\_say · 8 | e.message:findi("no") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Nihilist_Zeegarn.lua#L9) Nihilist, Toilmaster, Read, Cazic, Thule, unacceptable, cazic-thule, disbelief, granted, praise · request, question • SummonCursorItem A Ragged Book #18271 |
| event\_trade · 17 | Rites of Exoneration #18272 + Filled Penance Bag #24770 | [L18 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Nihilist_Zeegarn.lua#L18) Lucky, Praise, Cazic, Thule, cazic-thule, thinking, chance, earned, return · request, gratitude • Faction Brood of Kotiz #443 100 • Faction Legion of Cabilis #441 25 • QuestReward Drape of the Brood #12407 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00424

**Sartar the Unrivaled** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Sartar_the_Unrivaled.lua)

NPC candidates 82046

**Inputs** · Hail / What realm of heroes / What dark lord of fear / What past / What tales / What two masters / What truth / What visits / How did you defeat both masters / What rise to power / What tribe / What coin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Sartar_the_Unrivaled.lua#L3) \[Realm of Heroes\] · Sartar, Cazic, Thule, Removing, Realm, Heroes, cazic-thule, defeating, scoundrel, versatile, blessed · greeting · variable |
| event\_say · 4 | e.message:findi("What realm of heroes") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Sartar_the_Unrivaled.lua#L5) \[dark lord of Fear\] · Realm, Heroes, Cazic, Thule, Fear, cazic-thule, discipline, eventually, performed, paradise · request |
| event\_say · 6 | e.message:findi("What dark lord of fear") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Sartar_the_Unrivaled.lua#L7) \[past\] · Cazic, Thule, Long, appropriately, cazic-thule, attention, beginning, rewarding · directions, gratitude, greeting |
| event\_say · 8 | e.message:findi("What past") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Sartar_the_Unrivaled.lua#L9) \[tales\] · Cazic, Thule, Simply, Still, philosophers, cazic-thule, interested, particular, personally · gratitude, standing |
| event\_say · 10 | e.message:findi("What tales") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Sartar_the_Unrivaled.lua#L11) \[two masters\] · New, Sebilis, Emerald, Jungle, superiority, wilderness, beginning, different, testament |
| event\_say · 12 | e.message:findi("What two masters") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Sartar_the_Unrivaled.lua#L13) \[truth\] · eventually, existence, important, receiving, pleasure |
| event\_say · 14 | e.message:findi("What truth") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Sartar_the_Unrivaled.lua#L15) \[visits\] · However, Indeed, Yet, automatic, challenge, continued, perfected, switching · trade |
| event\_say · 16 | e.message:findi("What visits") | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Sartar_the_Unrivaled.lua#L17) \[defeat both masters\] · perspective, duplicity, knowledge, afforded, revealed · hunt, directions |
| event\_say · 18 | e.message:findi("How did you defeat both masters") | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Sartar_the_Unrivaled.lua#L19) \[rise to power\] · Defeat, beginning, momentary, defeated, remember, switched · hunt |
| event\_say · 20 | e.message:findi("What rise to power") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Sartar_the_Unrivaled.lua#L21) \[tribe\] · Through, destruction, ascension, knowledge, defeated, eventual · directions |
| event\_say · 22 | e.message:findi("What tribe") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Sartar_the_Unrivaled.lua#L23) Indeed, Soon, Often, Fortunately, Leave, successful, followers, forgotten, millennia, powerful · directions, standing · variable |
| event\_say · 24 | e.message:findi("What coin") | [L25 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Sartar_the_Unrivaled.lua#L25) Occasionally, individual, becoming, rewarded, perform, servant · request, gratitude, trade, standing |

## T00425

**Trooper Dagnav** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Trooper_Dagnav.lua)

NPC candidates 82018

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Trooper_Dagnav.lua#L3) Blast, frequent, frogloks, invaders, goblins, outpost |

## T00426

**Trooper Eglo** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Trooper_Eglo.lua)

NPC candidates 82033

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Trooper_Eglo.lua#L3) Cabilis, fisherman, catching, teeming, waters, heavy · trade |

## T00427

**Trooper Egrephit** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Trooper_Egrephit.lua)

NPC candidates 82029

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Trooper_Egrephit.lua#L3) Trooper, Egrephit, Keeping, Quite, broodlings, leave, rhyme, weave, game · standing, question |

## T00428

**Trooper Gegren** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Trooper_Gegren.lua)

NPC candidates 82025

**Inputs** · Hail / tower of death

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Trooper_Gegren.lua#L3) Tower, Death, unfortunate, approach, summoned, brother, rebirth · conflict |
| event\_say · 4 | e.message:findi("tower of death") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Trooper_Gegren.lua#L5) Brood, Kotiz, Its, experiments, laboratory, creatures, multitude, secluded · greeting, conflict |

## T00429

**Trooper Gryfkyz** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Trooper_Gryfkyz.lua)

NPC candidates 82023

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Trooper_Gryfkyz.lua#L3) Looking, Gauntlet, challenging, combatant, waiting, within, duel · question |

## T00430

**Trooper Hylpik** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Trooper_Hylpik.lua)

NPC candidates 82028

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Trooper_Hylpik.lua#L3) Block, encumbered, visit · directions |

## T00431

**Trooper Moggoz** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Trooper_Moggoz.lua)

NPC candidates 82020

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Trooper_Moggoz.lua#L3) Dreadlands, Green, Death, treasures, stories, valley, within, arose · conflict |

## T00432

**Trooper Neozite** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Trooper_Neozite.lua)

NPC candidates 82047

**Inputs** · Hail / lager

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Trooper_Neozite.lua#L3) \[Legion Lager\] · Legion, Lager, wouldn't |
| event\_say · 4 | e.message:findi("lager") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Trooper_Neozite.lua#L5) Legion, Maybe, East, Cabilis, bartender, becoming, favorite, grateful, amongst · directions, standing |
| event\_trade · 12 | Legion Lager #12463 | [L13 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Trooper_Neozite.lua#L13) favorite, troubles, begins, happy, weep · request • Faction Legion of Cabilis #441 5 • Faction Cabilis Residents #440 2 • Faction Scaled Mystics #445 2 • Faction Crusaders of Greenmist #442 2 • Faction Swift Tails #444 2 • QuestReward pool Curscale Skullcap #4270 \| Curscale Snout Mount #4271 \| Curscale Choker #4272 \| Curscale Tunic #4273 \| Curscale Shawl #4274 \| Curscale Cape #4275 \| Curscale Belt #4276 \| Curscale Sleeves #4277 \| Curscale Gloves #4279 \| Curscale Leggings #4280 \| Curscale Boots #4281 · XP 500 · coin math.random(0,9)c math.random(0,9) |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00433

**Trooper Ogmire** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Trooper_Ogmire.lua)

NPC candidates 82022

**Inputs** · sign the restraining order

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("sign the restraining order") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Trooper_Ogmire.lua#L3) Hand, eventually, legion, wicked, order, knew · request |
| event\_trade · 10 | Legion Order #18245 | [L11 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Trooper_Ogmire.lua#L11) hands, order, signs • QuestReward Legion Order #18246 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00434

**Trooper Ozlot** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Trooper_Ozlot.lua)

NPC candidates 82032

**Inputs** · hail / sign the restraining order

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Trooper_Ozlot.lua#L3) training, troopers, citizen, emperor, revelry · greeting |
| event\_say · 4 | e.message:findi("sign the restraining order") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Trooper_Ozlot.lua#L5) sabertooth, believe, canines, kitten, legion · request, hunt |
| event\_trade · - | — | [L11 stored text](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Trooper_Ozlot.lua#L11) sabertooth, canines, kitten, legion, order |
| event\_trade · 13 | Legion Order #18246 + Sabertooth Kitten Canine #12670 + Sabertooth Kitten Canine #12670 | [L14 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Trooper_Ozlot.lua#L14) suppose, finish, legion, leave, order · standing • Faction Legion of Cabilis #441 2 • Faction Cabilis Residents #440 1 • Faction Scaled Mystics #445 1 • Faction Crusaders of Greenmist #442 1 • Faction Swift Tails #444 1 • QuestReward Legion Order #18247 · XP 800 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T00435

**Trooper Ryzee** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Trooper_Ryzee.lua)

NPC candidates 82030

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Trooper_Ryzee.lua#L3) Brood, Kotiz, Cabilis, merchants, searching, trinkets, suggest, beyond |

## T00436

**Trooper Shyzin** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Trooper_Shyzin.lua)

NPC candidates 82021

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Trooper_Shyzin.lua#L3) Cabilis, crusaders, troopers, welcomed, healing, patrols |

## T00437

**Trooper Tygar** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Trooper_Tygar.lua)

NPC candidates 82031

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Trooper_Tygar.lua#L3) Can't, Tink, Babble, Temple, Terror, converse, suggest, tavern, duty, near · question |

## T00438

**Trooper Xaxxot** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Trooper_Xaxxot.lua)

NPC candidates 82024

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Trooper_Xaxxot.lua#L3) Kunark, extractor, purchase, expects, venture, lizard |

## T00439

**Trooper Yegmesh** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Trooper_Yegmesh.lua)

NPC candidates 82019

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/cabwest/Trooper_Yegmesh.lua#L3) Giant, Overthere, stingers, inhabit, tactics, babble, flames · question |


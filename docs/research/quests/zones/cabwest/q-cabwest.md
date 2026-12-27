# Cabilis West · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a mortician](#q00568) · [an Iksar hermit](#q00569) · [Gryzil](#q00535) · [Harbinger Glosk](#q00536) · [Izarod Fristan](#q00537) · [Jaxxtz](#q00538) · [Jondin](#q00539) · [Kamzar](#q00540) · [Keeper Bile](#q00541) · [Keeper Pain](#q00542) · [Keeper Rott](#q00543) · [Lybar](#q00544) · [Marthor](#q00545) · [Master Kyvix](#q00546) · [Master Rixiz](#q00547) · [Master Xydoz](#q00548) · [Mohin](#q00549) · [Nihilist Yeegarn](#q00550) · [Nihilist Zeegarn](#q00551) · [Sartar the Unrivaled](#q00552) · [Trooper Dagnav](#q00553) · [Trooper Eglo](#q00554) · [Trooper Egrephit](#q00555) · [Trooper Gegren](#q00556) · [Trooper Gryfkyz](#q00557) · [Trooper Hylpik](#q00558) · [Trooper Moggoz](#q00559) · [Trooper Neozite](#q00560) · [Trooper Ogmire](#q00561) · [Trooper Ozlot](#q00562) · [Trooper Ryzee](#q00563) · [Trooper Shyzin](#q00564) · [Trooper Tygar](#q00565) · [Trooper Xaxxot](#q00566) · [Trooper Yegmesh](#q00567)

## Q00568

**a mortician** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabwest/a_mortician.lua)

NPC candidates 82012

**Inputs** · hail / mortar and pestle / who.\* king / tower of death

Source text matches [T00440](../../zones/cabwest/t-cabwest.md#t00440). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00569

**an Iksar hermit** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabwest/an_Iksar_hermit.lua)

NPC candidates 82040

**Inputs** · hail / great sorcerer

Source text matches [T00441](../../zones/cabwest/t-cabwest.md#t00441). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00535

**Gryzil** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabwest/Gryzil.lua)

NPC candidates 82013

**Inputs** · Hail

Source text matches [T00407](../../zones/cabwest/t-cabwest.md#t00407). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00536

**Harbinger Glosk** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabwest/Harbinger_Glosk.lua)

NPC candidates 82044

**Inputs** · hail / keepers grotto / new revenant / four missing gems / forge of dalnir / gem of reflection / menace

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabwest/Harbinger_Glosk.lua#L3) interrupt, chanting, reason, halts, small · question |
| event\_say · 4 | e.message:findi("keepers grotto") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabwest/Harbinger_Glosk.lua#L5) Keepers, Grotto, Gauntlet, called, circle, scribe, spells, arena · directions |
| event\_say · 6>7 | e.message:findi("new revenant") → player:GetFactionValue(NPC) \>= 200 | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabwest/Harbinger_Glosk.lua#L8) \[Four Missing Gems / Grand Forge of Dalnir\] · Four, Missing, Gems, Quest, Grand, Forge, Dalnir, Within, Sceptre, Revenant, Skullcap, incomplete, combine, command · request, directions • SummonCursorItem Unfinished Sceptre #12873 |
| event\_say · 6>10 | e.message:findi("new revenant") → player:GetFactionValue(NPC) \>= 0 | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabwest/Harbinger_Glosk.lua#L11) Brood, Kotiz, devotion, discuss, things, shown |
| event\_say · 6>12 | e.message:findi("new revenant") → otherwise | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabwest/Harbinger_Glosk.lua#L13) Brood, Kotiz, Begone, simpleton, blood, speak, ally, boil · directions, standing, conflict |
| event\_say · 15>16 | e.message:findi("four missing gems") → player:GetFactionValue(NPC) \>= 200 | [L17 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabwest/Harbinger_Glosk.lua#L17) Eye, Rokgus, Gem, Yet, Heart, Torsis, Crown, Jewel, Ganak, missing, sceptre, gems |
| event\_say · 15>18 | e.message:findi("four missing gems") → player:GetFactionValue(NPC) \>= 0 | [L19 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabwest/Harbinger_Glosk.lua#L19) Brood, Kotiz, devotion, discuss, things, shown |
| event\_say · 15>20 | e.message:findi("four missing gems") → otherwise | [L21 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabwest/Harbinger_Glosk.lua#L21) Brood, Kotiz, Begone, simpleton, blood, speak, ally, boil · directions, standing, conflict |
| event\_say · 23>24 | e.message:findi("forge of dalnir") → player:GetFactionValue(NPC) \>= 200 | [L25 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabwest/Harbinger_Glosk.lua#L25) Haggle, Baron, Dalnir, scratches, ancients, belonged, tolerate, ancient |
| event\_say · 23>26 | e.message:findi("forge of dalnir") → player:GetFactionValue(NPC) \>= 0 | [L27 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabwest/Harbinger_Glosk.lua#L27) Brood, Kotiz, devotion, discuss, things, shown |
| event\_say · 23>28 | e.message:findi("forge of dalnir") → otherwise | [L29 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabwest/Harbinger_Glosk.lua#L29) Brood, Kotiz, Begone, simpleton, blood, speak, ally, boil · directions, standing, conflict |
| event\_say · 31 | e.message:findi("gem of reflection") | [L32 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabwest/Harbinger_Glosk.lua#L32) \[menace\] · Ixpacan, scoundrel, ridding, league, menace, person · hunt |
| event\_say · 33 | e.message:findi("menace") | [L34 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabwest/Harbinger_Glosk.lua#L34) information, suppliers, attacked, marauder, several · request |
| event\_trade · - | — | [L40 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabwest/Harbinger_Glosk.lua#L40) revenant, skullcap, sceptre, await, both |
| event\_trade · 42 | Guild Summons #18207 | [L43 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabwest/Harbinger_Glosk.lua#L43) \[Keepers Grotto\] · Another, Brood, Kotiz, Through, Keepers, Grotto, Iksar, Xydoz, apprentice, knowledge, scholars, ancient, circles · directions • Faction Brood of Kotiz #443 100 • Faction Legion of Cabilis #441 25 • QuestReward Drape of the Brood #12407 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · 48 | player:GetFactionValue(NPC) \>= 100 and Sceptre of Emperor Vekin #12874 + Revenant Skullcap #4265 | [L49 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabwest/Harbinger_Glosk.lua#L49) Sorceror, adventures, sorcerers, treasured, presents, skullcap · variable • Faction Brood of Kotiz #443 10 • Faction Legion of Cabilis #441 2 • QuestReward Sorcerer Skullcap #4266 · XP 10000 · coin 0c 0s 0g 2p |
| event\_trade · 53 | Illegible Note: Boots #14794 | [L54 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabwest/Harbinger_Glosk.lua#L54) venomously, disturbed, important, hisses, hope • [L55 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabwest/Harbinger_Glosk.lua#L55) Show, Rixiz, necromancer, recovering, coughing, reading, violent • QuestReward Illegible Note: Boots #14794 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 57 | Illegible Note: Greaves #14793 | [L58 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabwest/Harbinger_Glosk.lua#L58) Xydoz, shuddering, irritated, obviously, continue, finished · request • [L59 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabwest/Harbinger_Glosk.lua#L59) carefully, watches, leave · standing • QuestReward Illegible Note: Greaves #14793 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q00537

**Izarod Fristan** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabwest/Izarod_Fristan.lua)

NPC candidates 82005

**Inputs** · Hail / what scrolls?

Source text matches [T00409](../../zones/cabwest/t-cabwest.md#t00409). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00538

**Jaxxtz** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabwest/Jaxxtz.lua)

NPC candidates 82011

**Inputs** · Hail / Vagnar / Dragon kin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("Hail") | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabwest/Jaxxtz.lua#L4) purchase, supplies, special, anyway, eleven · greeting, question · variable |
| event\_say · 2>5 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("Vagnar") and player:GetFaction(NPC) \< 6 | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabwest/Jaxxtz.lua#L6) \[Dragon kin\] · Vagnar, Unless, Dragon, destruction, supposedly, someone, always, bought · question |
| event\_say · 2>7 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("Dragon kin") and player:GetFaction(NPC) \< 6 | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabwest/Jaxxtz.lua#L8) Sarnaks, intrusion, cleanse, secrets, needed, sarnak |
| event\_say · 10>11 | otherwise → e.message:findi("Hail") | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabwest/Jaxxtz.lua#L12) purchase, supplies, special, anyway, eleven · greeting, question · variable |

## Q00539

**Jondin** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabwest/Jondin.lua)

NPC candidates 82017

**Inputs** · Hail / haggle baron / simple mission / fern flowers / bone chips

Source text matches [T00411](../../zones/cabwest/t-cabwest.md#t00411). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00540

**Kamzar** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabwest/Kamzar.lua)

NPC candidates 82016

**Inputs** · Hail

Source text matches [T00412](../../zones/cabwest/t-cabwest.md#t00412). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00541

**Keeper Bile** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabwest/Keeper_Bile.lua)

NPC candidates 82038

**Inputs** · hail / collect components

Source text matches [T00413](../../zones/cabwest/t-cabwest.md#t00413). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00542

**Keeper Pain** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabwest/Keeper_Pain.lua)

NPC candidates 82034

**Inputs** · hail / wand of pain

Source text matches [T00414](../../zones/cabwest/t-cabwest.md#t00414). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00543

**Keeper Rott** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabwest/Keeper_Rott.lua)

NPC candidates 82035

**Inputs** · hail / chosen occultist / additional mission / second two pages

Source text matches [T00415](../../zones/cabwest/t-cabwest.md#t00415). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00544

**Lybar** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabwest/Lybar.lua)

NPC candidates 82015

**Inputs** · Hail

Source text matches [T00416](../../zones/cabwest/t-cabwest.md#t00416). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00545

**Marthor** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabwest/Marthor.lua)

NPC candidates 82048

**Inputs** · hail / master tynn \| Brew \| Brew1 / tynnonium \| Brew \| Brew2

Source text matches [T00417](../../zones/cabwest/t-cabwest.md#t00417). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00546

**Master Kyvix** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabwest/Master_Kyvix.lua)

NPC candidates 82041

**Inputs** · hail / New components / apprentice of the third rank / true mission / Kor Sha Candlestick

Source text matches [T00418](../../zones/cabwest/t-cabwest.md#t00418). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00547

**Master Rixiz** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabwest/Master_Rixiz.lua)

NPC candidates 82042

**Inputs** · hail / third rank skullcap / bidding of the tower / embalming fluid

Source text matches [T00419](../../zones/cabwest/t-cabwest.md#t00419). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00548

**Master Xydoz** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabwest/Master_Xydoz.lua)

NPC candidates 82043

**Inputs** · hail / apprentice / sarnak / second rank skullcap / faded tapestry / kor sha / adept at tailoring

Source text matches [T00420](../../zones/cabwest/t-cabwest.md#t00420). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00549

**Mohin** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabwest/Mohin.lua)

NPC candidates 82014

**Inputs** · Hail

Source text matches [T00421](../../zones/cabwest/t-cabwest.md#t00421). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00550

**Nihilist Yeegarn** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabwest/Nihilist_Yeegarn.lua)

NPC candidates 82027

**Inputs** · Hail

Source text matches [T00422](../../zones/cabwest/t-cabwest.md#t00422). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00551

**Nihilist Zeegarn** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabwest/Nihilist_Zeegarn.lua)

NPC candidates 82026

**Inputs** · hail / yes / no

Source text matches [T00423](../../zones/cabwest/t-cabwest.md#t00423). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00552

**Sartar the Unrivaled** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabwest/Sartar_the_Unrivaled.lua)

NPC candidates 82046

**Inputs** · Hail / What realm of heroes / What dark lord of fear / What past / What tales / What two masters / What truth / What visits / How did you defeat both masters / What rise to power / What tribe / What coin

Source text matches [T00424](../../zones/cabwest/t-cabwest.md#t00424). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00553

**Trooper Dagnav** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabwest/Trooper_Dagnav.lua)

NPC candidates 82018

**Inputs** · Hail

Source text matches [T00425](../../zones/cabwest/t-cabwest.md#t00425). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00554

**Trooper Eglo** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabwest/Trooper_Eglo.lua)

NPC candidates 82033

**Inputs** · Hail

Source text matches [T00426](../../zones/cabwest/t-cabwest.md#t00426). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00555

**Trooper Egrephit** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabwest/Trooper_Egrephit.lua)

NPC candidates 82029

**Inputs** · Hail

Source text matches [T00427](../../zones/cabwest/t-cabwest.md#t00427). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00556

**Trooper Gegren** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabwest/Trooper_Gegren.lua)

NPC candidates 82025

**Inputs** · Hail / tower of death

Source text matches [T00428](../../zones/cabwest/t-cabwest.md#t00428). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00557

**Trooper Gryfkyz** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabwest/Trooper_Gryfkyz.lua)

NPC candidates 82023

**Inputs** · Hail

Source text matches [T00429](../../zones/cabwest/t-cabwest.md#t00429). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00558

**Trooper Hylpik** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabwest/Trooper_Hylpik.lua)

NPC candidates 82028

**Inputs** · Hail

Source text matches [T00430](../../zones/cabwest/t-cabwest.md#t00430). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00559

**Trooper Moggoz** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabwest/Trooper_Moggoz.lua)

NPC candidates 82020

**Inputs** · Hail

Source text matches [T00431](../../zones/cabwest/t-cabwest.md#t00431). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00560

**Trooper Neozite** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabwest/Trooper_Neozite.lua)

NPC candidates 82047

**Inputs** · Hail / lager

Source text matches [T00432](../../zones/cabwest/t-cabwest.md#t00432). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00561

**Trooper Ogmire** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabwest/Trooper_Ogmire.lua)

NPC candidates 82022

**Inputs** · sign the restraining order

Source text matches [T00433](../../zones/cabwest/t-cabwest.md#t00433). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00562

**Trooper Ozlot** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabwest/Trooper_Ozlot.lua)

NPC candidates 82032

**Inputs** · hail / sign the restraining order

Source text matches [T00434](../../zones/cabwest/t-cabwest.md#t00434). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00563

**Trooper Ryzee** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabwest/Trooper_Ryzee.lua)

NPC candidates 82030

**Inputs** · Hail

Source text matches [T00435](../../zones/cabwest/t-cabwest.md#t00435). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00564

**Trooper Shyzin** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabwest/Trooper_Shyzin.lua)

NPC candidates 82021

**Inputs** · Hail

Source text matches [T00436](../../zones/cabwest/t-cabwest.md#t00436). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00565

**Trooper Tygar** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabwest/Trooper_Tygar.lua)

NPC candidates 82031

**Inputs** · Hail

Source text matches [T00437](../../zones/cabwest/t-cabwest.md#t00437). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00566

**Trooper Xaxxot** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabwest/Trooper_Xaxxot.lua)

NPC candidates 82024

**Inputs** · Hail

Source text matches [T00438](../../zones/cabwest/t-cabwest.md#t00438). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00567

**Trooper Yegmesh** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/cabwest/Trooper_Yegmesh.lua)

NPC candidates 82019

**Inputs** · Hail

Source text matches [T00439](../../zones/cabwest/t-cabwest.md#t00439). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.


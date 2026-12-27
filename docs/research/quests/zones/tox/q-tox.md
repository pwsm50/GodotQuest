# Toxxulia Forest · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a kobold caster](#q05676) · [a skeleton](#q05658) · [a skeleton](#q05661) · [abandoned heretic pet](#q05662) · [abandoned heretic pet](#q05677) · [Aglthin Dasmore](#q05663) · [Elial Brook](#q05664) · [Emil Parsini](#q05665) · [Ilanics skeleton](#q05666) · [Jalen Goldsinger](#q05667) · [Knarthenne Skurl](#q05668) · [Lanivon Baxer](#q05669) · [Lorisyn Oakwynd](#q05670) · [Phaeril Nightshire](#q05659) · [Rungupp](#q05671) · [Sentinel Creot](#q05672) · [Sentinel Drom](#q05673) · [Sentinel Flavius](#q05674) · [Shintar Vinlail](#q05675) · [Veisha Fathomwalker](#q05660)

## Q05676

**a kobold caster** · trade, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tox/a_kobold_caster.lua)

NPC candidates 38172

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 600000 |
| event\_timer · - | — | depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q05658

**a skeleton** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tox/%23%23a_skeleton.lua)

NPC candidates 38010

**Inputs** · hail

Source text matches [T05355](../../zones/tox/t-tox.md#t05355). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05661

**a skeleton** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tox/%23a_skeleton.lua)

NPC candidates 38009

**Inputs** · hail

Source text matches [T05358](../../zones/tox/t-tox.md#t05358). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05662

**abandoned heretic pet** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tox/%23abandoned_heretic_pet.lua)

NPC candidates 38012

Source text matches [T05359](../../zones/tox/t-tox.md#t05359). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05677

**abandoned heretic pet** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tox/abandoned_heretic_pet.lua)

NPC candidates 38139

Source text matches [T05372](../../zones/tox/t-tox.md#t05372). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05663

**Aglthin Dasmore** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tox/Aglthin_Dasmore.lua)

NPC candidates 38038

**Inputs** · hail

Source text matches [T05360](../../zones/tox/t-tox.md#t05360). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05664

**Elial Brook** · say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tox/Elial_Brook.lua)

NPC candidates 38061

**Inputs** · hail / beast / dragon / heretic / prisoner / magician / tunic

Source text matches [T05361](../../zones/tox/t-tox.md#t05361). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05665

**Emil Parsini** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tox/Emil_Parsini.lua)

NPC candidates 38074

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tox/Emil_Parsini.lua#L3) Parsini, woodworker, family, master, offer, meet · variable |
| event\_trade · 10 | a sealed letter #18833 | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tox/Emil_Parsini.lua#L11) Odus, Maybe, Qeynos, woodworker, retrieve, another, cobbler, combine · directions • Faction Merchants of Erudin #289 5 • Faction High Council of Erudin #266 3 • Faction High Guard of Erudin #267 3 • QuestReward Peacekeeper Staff #17917 · XP 2500 · coin 0c 0s 0g 0p |
| event\_trade · 17 | Wooden Shards #13824 | [L18 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tox/Emil_Parsini.lua#L18) Wonderful, treants, flasks, having, nicely, shards · hunt, gratitude • Faction Merchants of Erudin #289 5 • Faction High Council of Erudin #266 3 • Faction High Guard of Erudin #267 3 • QuestReward Treant Resin #13822 · XP 2500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q05666

**Ilanics skeleton** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tox/Ilanics_skeleton.lua)

NPC candidates 38150

**Inputs** · hail / scroll

Source text matches [T05363](../../zones/tox/t-tox.md#t05363). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05667

**Jalen Goldsinger** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tox/Jalen_Goldsinger.lua)

NPC candidates 38066

**Inputs** · hail / crystal / potion

Source text matches [T05364](../../zones/tox/t-tox.md#t05364). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05668

**Knarthenne Skurl** · say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tox/Knarthenne_Skurl.lua)

NPC candidates 38058

**Inputs** · Hail / heart of an innocent

Source text matches [T05365](../../zones/tox/t-tox.md#t05365). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05669

**Lanivon Baxer** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tox/Lanivon_Baxer.lua)

NPC candidates 38064

**Inputs** · hail

Source text matches [T05366](../../zones/tox/t-tox.md#t05366). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05670

**Lorisyn Oakwynd** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tox/Lorisyn_Oakwynd.lua)

**Inputs** · hail / beast / report / poison / escape / planar disturbance / bloodsabers / reward

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "ww", 3600000 |
| event\_timer · - | — | unique\_spawn 38239, 0, 0, 2515, 592, -28.7, 195 |
| event\_timer · - | — | [L7 zone\_emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tox/Lorisyn_Oakwynd.lua#L7) everything, distance, eerily, silent, heard |
| event\_say · 11 | e.message:findi("hail") | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tox/Lorisyn_Oakwynd.lua#L12) \[beasts / planar disturbance\] · Beware, flame-orange, lycanthropes, disturbance, quantities, increased · warning |
| event\_say · 13 | e.message:findi("beast") | [L14 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tox/Lorisyn_Oakwynd.lua#L14) \[reports\] · anything, werewolf, reports, almost, attack · conflict |
| event\_say · 15 | e.message:findi("report") | [L16 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tox/Lorisyn_Oakwynd.lua#L16) \[poison\] · Fangbreakers, werewolves, contains, renowned, severely, werewolf |
| event\_say · 17 | e.message:findi("poison") | [L18 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tox/Lorisyn_Oakwynd.lua#L18) \[escaped\] · Because, poison-tipped, fearsome, escaped, tracked, afraid · hunt |
| event\_say · 19 | e.message:findi("escape") | [L20 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tox/Lorisyn_Oakwynd.lua#L20) \[reward\] · concoction, lumbering, approach, consider, already · request, gratitude, conflict |
| event\_say · 21 | e.message:findi("planar disturbance") | [L22 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tox/Lorisyn_Oakwynd.lua#L22) \[Bloodsabers\] · Bloodsabers, Qeynos, Rumor, Strong, investigating, extraplanar, activities, werewolves, creatures · gratitude, conflict |
| event\_say · 23 | e.message:findi("bloodsabers") | [L24 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tox/Lorisyn_Oakwynd.lua#L24) Normally, However, God, Disease, Magic, Druzzil, necromancers, erratically, worshippers, worshipping, strangely |
| event\_say · 25 | e.message:findi("reward") and player:GetFactionValue(NPC) \>= 1900 | [L26 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tox/Lorisyn_Oakwynd.lua#L26) Praise, Tunare, Plaguebringer, Paladin, Marnek, Something, Planar, excursion, strangely, suffering, chanting, directly • SummonCursorItem Ghostly Bridle #31492 |
| event\_say · 28 | e.message:findi("reward") and player:GetFactionValue(NPC) \< 1900 | [L29 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tox/Lorisyn_Oakwynd.lua#L29) While, contribute, consider, research, efforts, someone |
| event\_trade · 36 | ? #2662 | [L37 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tox/Lorisyn_Oakwynd.lua#L37) lycanthropes, creatures, effective, against, applies · gratitude, conflict • QuestReward Darkwood Staff #6048 · XP 5000 · coin 0c 0s 0g 0p • Faction The Oakwynd Twins #20000 50 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q05659

**Phaeril Nightshire** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tox/%23Phaeril_Nightshire.lua)

NPC candidates 38081

**Inputs** · hail

Source text matches [T05356](../../zones/tox/t-tox.md#t05356). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05671

**Rungupp** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tox/Rungupp.lua)

NPC candidates 38134

Source text matches [T05367](../../zones/tox/t-tox.md#t05367). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05672

**Sentinel Creot** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tox/Sentinel_Creot.lua)

NPC candidates 38053

Source text matches [T05368](../../zones/tox/t-tox.md#t05368). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05673

**Sentinel Drom** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tox/Sentinel_Drom.lua)

NPC candidates 38076

**Inputs** · Hail

Source text matches [T05369](../../zones/tox/t-tox.md#t05369). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05674

**Sentinel Flavius** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tox/Sentinel_Flavius.lua)

NPC candidates 38075

**Inputs** · Hail

Source text matches [T05370](../../zones/tox/t-tox.md#t05370). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05675

**Shintar Vinlail** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tox/Shintar_Vinlail.lua)

NPC candidates 38067

**Inputs** · hail / mission / moohank / binnlin / heretic / prisoner / wait

Source text matches [T05371](../../zones/tox/t-tox.md#t05371). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05660

**Veisha Fathomwalker** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/tox/%23Veisha_Fathomwalker.lua)

NPC candidates 38021

**Inputs** · hail / phaeril / position

Source text matches [T05357](../../zones/tox/t-tox.md#t05357). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.


# West Commonlands · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a Tortured Revenant](#q00676) · [Dragoon Zytl](#q00663) · [Duggin Scumber](#q00664) · [Guard Colin](#q00665) · [Guard Valon](#q00666) · [Jahsohn Aksot](#q00667) · [Kizdean Gix](#q00668) · [Mojax Hikspin](#q00669) · [Noresa Sparkle](#q00670) · [Ranvigoz Tonsmith](#q00671) · [Simon Aldicott](#q00672) · [Skipynn Stoneheart](#q00673) · [Timtok Tonsmith](#q00674) · [Wallin Slyfoot](#q00675)

## Q00676

**a Tortured Revenant** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/commons/a_Tortured_Revenant.lua)

NPC candidates 21031

Source text matches [T00545](../../zones/commons/t-commons.md#t00545). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00663

**Dragoon Zytl** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/commons/Dragoon_Zytl.lua)

NPC candidates 21141

See the source for control flow or shared behavior.

## Q00664

**Duggin Scumber** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/commons/Duggin_Scumber.lua)

NPC candidates 21136

Source text matches [T00533](../../zones/commons/t-commons.md#t00533). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00665

**Guard Colin** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/commons/Guard_Colin.lua)

NPC candidates 21117

**Inputs** · hail / no

Source text matches [T00534](../../zones/commons/t-commons.md#t00534). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00666

**Guard Valon** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/commons/Guard_Valon.lua)

NPC candidates 21109

**Inputs** · hail / dangers.\* commonlands / assist.\* militia / no / hunt dervish cutthroats

Source text matches [T00535](../../zones/commons/t-commons.md#t00535). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00667

**Jahsohn Aksot** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/commons/Jahsohn_Aksot.lua)

NPC candidates 21043

**Inputs** · hail / rykas / words / what task

Source text matches [T00536](../../zones/commons/t-commons.md#t00536). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00668

**Kizdean Gix** · say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/commons/Kizdean_Gix.lua)

NPC candidates 21006

**Inputs** · hail / thex mallet / utalk adarev otcin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/commons/Kizdean_Gix.lua#L3) business, chitchat, little, waste, gone |
| event\_say · 4 | e.message:findi("thex mallet") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/commons/Kizdean_Gix.lua#L5) Thex, Mallet, Norrath, Queen, Cristanos, Loveal, commands, creation, ancient, special, itself · request, directions |
| event\_say · 6 | e.message:findi("utalk adarev otcin") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/commons/Kizdean_Gix.lua#L7) \[Thex Mallet\] · Dead, Loveal, Inside, Befallen, Thex, Mallet, Hubard, information, assistance, assistant, returned, quickly · request, directions • SummonCursorItem A Tattered Cloth Note #18891 |
| event\_death\_complete · 13 | math.random(100) \< 15 | unique\_spawn Dragoon\_Zytl · 21141, 0, 0, 3036, -706, -39, 0 |

## Q00669

**Mojax Hikspin** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/commons/Mojax_Hikspin.lua)

NPC candidates 21120

**Inputs** · hail / job / qeynos / hall of truth / antonius bayle

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/commons/Mojax_Hikspin.lua#L3) \[job\] · Skipynn, different, biting, pretty, tells, fish · question |
| event\_say · 4 | e.message:findi("job") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/commons/Mojax_Hikspin.lua#L5) \[Antonius Bayle / Qeynos\] · Antonius, Bayle, Qeynos, messenger, ruler, city |
| event\_say · 6 | e.message:findi("qeynos") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/commons/Mojax_Hikspin.lua#L7) Huh, Qeynos, Antonica, You'd, influence, mightiest, stretches, horizons, journey · directions, question |
| event\_say · 8 | e.message:findi("hall of truth") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/commons/Mojax_Hikspin.lua#L9) expecting, parched, bottle, milk, note · question |
| event\_say · 10 | e.message:findi("antonius bayle") | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/commons/Mojax_Hikspin.lua#L11) Antonius, Bayle, Antonica, Norrath, Surely, continent, powerful, named, rules, city · question |
| event\_trade · 19 | not NPC:IsMoving() and milk \> 0 | [L21 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/commons/Mojax_Hikspin.lua#L21) Aaahhhh, refreshing, bedroll, inside, sound, note • Faction Knights of Truth #281 1 • Faction Dismal Rage #271 -1 • Faction The Freeport Militia #330 -1 • Faction Steel Warriors #311 1 • Faction Priests of Marr #362 1 • QuestReward none · XP 1 · coin 0c 0s 0g 0p • unique\_spawn Duggin\_Scumber · 21136, 8, 0, 2720, -520, -51, 0 |
| event\_trade · 19>32 | not NPC:IsMoving() and milk \> 0 → NPC.Grid == 0 | start eq.ChooseRandom(9,10) |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_waypoint\_arrive · 40 | (NPC.Grid == 9 and e.wp == 22) or (NPC.Grid == 10 and e.wp == 46) | [L41 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/commons/Mojax_Hikspin.lua#L41) Eastyana, Temple, Marr, goodbye, behind, marker |

## Q00670

**Noresa Sparkle** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/commons/Noresa_Sparkle.lua)

NPC candidates 21069

**Inputs** · hail / Kizdean / Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/commons/Noresa_Sparkle.lua#L3) \[Kizdean\] · Wou, Kizdean, return, quick · request, greeting, trade, question |
| event\_say · 4 | e.message:findi("Kizdean") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/commons/Noresa_Sparkle.lua#L5) Sshhh, save |
| event\_say · 7>8 | player:IsSelfFound() \>= 1 or player:IsSoloOnly() == 1 → e.message:findi("Hail") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/commons/Noresa_Sparkle.lua#L9) Glyssa, Sonshaw, Freeport, enchantments, silver, call, gold, seek · directions, trade |
| event\_trade · 17 | A Sparkle Purse #17931 | [L18 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/commons/Noresa_Sparkle.lua#L18) craftsman, original, captive, horrid, stolen · request, directions, gratitude • QuestReward A Tiny Key #12352 · XP 15000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q00671

**Ranvigoz Tonsmith** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/commons/Ranvigoz_Tonsmith.lua)

NPC candidates 21041

**Inputs** · hail / resize / crafted armor

Source text matches [T00540](../../zones/commons/t-commons.md#t00540). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00672

**Simon Aldicott** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/commons/Simon_Aldicott.lua)

NPC candidates 21011

**Inputs** · hail / funeral service

Source text matches [T00541](../../zones/commons/t-commons.md#t00541). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00673

**Skipynn Stoneheart** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/commons/Skipynn_Stoneheart.lua)

NPC candidates 21056

**Inputs** · hail

Source text matches [T00542](../../zones/commons/t-commons.md#t00542). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00674

**Timtok Tonsmith** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/commons/Timtok_Tonsmith.lua)

NPC candidates 21040

**Inputs** · hail / resize / crafted armor

Source text matches [T00543](../../zones/commons/t-commons.md#t00543). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00675

**Wallin Slyfoot** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/commons/Wallin_Slyfoot.lua)

NPC candidates 21049

**Inputs** · hail / assist

Source text matches [T00544](../../zones/commons/t-commons.md#t00544). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.


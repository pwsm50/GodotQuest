# feerrott2 · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Dorran Flightfoot](#i01759) · [Kavri Flightfoot](#i01760)

## I01759

**Dorran Flightfoot** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott2/%2523Dorran_Flightfoot.lua)

NPC candidates 700025

**Inputs** · hail / lizardman patrols / thin them out

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott2/%2523Dorran_Flightfoot.lua#L3) \[lizardman patrols\] · Renn, Kavri, Unfortunately, There's, adventure, lizardman, regarding, pleasant, patrols · standing · variable • [L3 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott2/%2523Dorran_Flightfoot.lua#L3) lizardman, patrols |
| event\_say · 4 | e.message:findi("lizardman patrols") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott2/%2523Dorran_Flightfoot.lua#L5) \[thin them out\] · problematic, imbalance, lizardman, becoming, continue · question · variable • [L5 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott2/%2523Dorran_Flightfoot.lua#L5) thin |
| event\_say · 6 | e.message:findi("thin them out") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott2/%2523Dorran_Flightfoot.lua#L7) appreciated, goes · variable • [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott2/%2523Dorran_Flightfoot.lua#L8) Unfortunately, task · request |

## I01760

**Kavri Flightfoot** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott2/%2523Kavri_Flightfoot.lua)

NPC candidates 700024

**Inputs** · hail / wolves / willing to get / spiders / would

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott2/%2523Kavri_Flightfoot.lua#L3) \[wolves  /  spiders\] · Vasha, Although, gathering, materials, stretches, actually, material · variable • [L3 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott2/%2523Kavri_Flightfoot.lua#L3) wolves • [L3 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott2/%2523Kavri_Flightfoot.lua#L3) spiders |
| event\_say · 4 | e.message:findi("wolves") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott2/%2523Kavri_Flightfoot.lua#L5) \[willing to get\] · Feerrott, Oddly, bedspreads, discovered, tanglefang, extremely, superior · question · variable • [L5 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott2/%2523Kavri_Flightfoot.lua#L5) willing |
| event\_say · 6 | e.message:findi("willing to get") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott2/%2523Kavri_Flightfoot.lua#L8) Karui, Having, Udra, humbling, stature, friend, person, quite • [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott2/%2523Kavri_Flightfoot.lua#L9) Unfortunately, task · request |
| event\_say · 10 | e.message:findi("spiders") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott2/%2523Kavri_Flightfoot.lua#L11) \[would\] · Cloth, orbweavers, protective, extremely, orbweaver, properly · question · variable • [L11 say\_link](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott2/%2523Kavri_Flightfoot.lua#L11) See source |
| event\_say · 12 | e.message:findi("would") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott2/%2523Kavri_Flightfoot.lua#L14) Karui, Having, Udra, humbling, stature, friend, person, quite • [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/feerrott2/%2523Kavri_Flightfoot.lua#L15) Unfortunately, task · request |


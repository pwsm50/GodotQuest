# East Commonlands · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[A Shady Banker](#q00917) · [a shady smuggler](#q00931) · [Agent of Druzzil](#q00918) · [Altunic Jartin](#q00919) · [Bubar](#q00920) · [Caducaeus Twinfang](#q00921) · [Durac](#q00922) · [Guard Reskin](#q00923) · [Guard Tolus](#q00924) · [Harley](#q00925) · [Jimble Woodentoe](#q00926) · [Lorisyn Oakwynd](#q00927) · [Pardor the Blessed](#q00928) · [S\`Dahg](#q00916) · [Sergeant Slate](#q00929) · [Speedz the Quickhand](#q00930)

## Q00917

**A Shady Banker** · say · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/ecommons/A_Shady_Banker.lua)

NPC candidates 22501

**Inputs** · its all ogre now / gettin froaky with it

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>6 | e.message:findi("its all ogre now") and player:Admin() \> 0 → clients ~= nil | SetRace 10 |
| event\_say · 15>20 | e.message:findi("gettin froaky with it") and player:Admin() \> 0 → clients ~= nil | SetRace 26 |

## Q00931

**a shady smuggler** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/ecommons/a_shady_smuggler.lua)

**Inputs** · hail / '- \|

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| MLM · - | — | pairsByKeys pairsByKeys t |
| MLM · 21 | v.c == nil or player.GM or v.c(e) or eq.get\_data(player:CharacterID() .. "-" .. k) ~= "" | [L22 say\_link](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/ecommons/a_shady_smuggler.lua#L22) variable |
| MLM · 27 | i == 5 | [L28 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/ecommons/a_shady_smuggler.lua#L28) variable |
| MLM · 33 | i \> 0 | [L34 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/ecommons/a_shady_smuggler.lua#L34) variable |
| callback 40 · - | — | MovePC 55, -35, 47, 4, 0 |
| callback 41 · - | — | MovePC 106, -417, 1362, 3.70, 0 |
| callback 42 · - | — | MovePC 24, -338, 75, 20, 0 |
| callback 43 · - | — | MovePC 23, 808, 712, 21, 0 |
| callback 44 · - | — | MovePC 61, 94, -25, 3, 0 |
| callback 45 · - | — | MovePC 62, -790, 320, -10, 0 |
| callback 46 · - | — | MovePC 10, -648, -1097, -52.2, 0 |
| callback 47 · - | — | MovePC 8, 211, -296, 4, 0 |
| callback 48 · - | — | MovePC 9, 181, 335, -24, 0 |
| callback 49 · - | — | MovePC 54, -136, -30, 78, 255 |
| callback 50 · - | — | MovePC 52, 0, -100, 3, 0 |
| callback 51 · - | — | MovePC 29, 0, 0, 3, 0 |
| callback 52 · - | — | MovePC 60, -2, -18, 3, 0 |
| callback 53 · - | — | MovePC 67, -267, 414, 3.75, 0 |
| file · - | — | [L54 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/ecommons/a_shady_smuggler.lua#L54) Neriak, Foreign, Quarter |
| callback 54 · - | — | MovePC 40, 157, -3, 31, 0 |
| callback 55 · - | — | MovePC 41, -500, 3, -10, 0 |
| file · - | — | [L56 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/ecommons/a_shady_smuggler.lua#L56) Neriak, Gate |
| callback 56 · - | — | MovePC 42, -969, 892, -52, 0 |
| callback 57 · - | — | MovePC 49, -99, -345, 4, 0 |
| callback 58 · - | — | MovePC 75, 200, 800, 3, 0 |
| file · - | — | [L59 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/ecommons/a_shady_smuggler.lua#L59) Qeynos, Aqueduct, System |
| callback 59 · - | — | MovePC 45, 80, 860, -38, 0 |
| callback 60 · - | — | MovePC 1, 0, 10, 5, 0 |
| callback 61 · - | — | MovePC 2, -74, 428, 3, 0 |
| callback 62 · - | — | MovePC 19, 0, 0, 4, 0 |
| callback 63 · - | — | MovePC 3, 0, 0, 2, 0 |
| file · - | — | [L67 say\_link](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/ecommons/a_shady_smuggler.lua#L67) \[Ask about Cities..\] · Ask, Cities |
| callback 67 · - | — | MLM MLM e, callbacks.cities |
| event\_say · 72 | e.message:findi("hail") | [L73 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/ecommons/a_shady_smuggler.lua#L73) Druzzil, She's, You're, certainly, smuggler, whispers, escaped, friend · greeting • pairsByKeys pairsByKeys callbacks.menu |
| event\_say · 72>75 | e.message:findi("hail") → v.c == nil or player.GM or v.c(e) | [L76 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/ecommons/a_shady_smuggler.lua#L76) variable |

## Q00918

**Agent of Druzzil** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/ecommons/Agent_of_Druzzil.lua)

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("Hail") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/ecommons/Agent_of_Druzzil.lua#L5) Quarm, War, Battle, Best, Goddess, Magic, Druzzil, contractually, automaton, obligated, function, gnomish · greeting · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q00919

**Altunic Jartin** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/ecommons/Altunic_Jartin.lua)

NPC candidates 22069

**Inputs** · hail / Where is your house

Source text matches [T00772](../../zones/ecommons/t-ecommons.md#t00772). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00920

**Bubar** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/ecommons/Bubar.lua)

NPC candidates 22033

**Inputs** · hail / gem case

Source text matches [T00773](../../zones/ecommons/t-ecommons.md#t00773). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00921

**Caducaeus Twinfang** · say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/ecommons/Caducaeus_Twinfang.lua)

NPC candidates 22522

**Inputs** · hail / light

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/ecommons/Caducaeus_Twinfang.lua#L3) \[light\] · rogues, light, monks, asks, walk |
| event\_say · 4 | e.message:findi("light") | [L5 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/ecommons/Caducaeus_Twinfang.lua#L5) Caducaeus, Savage, memory, forms, light, hand • SummonCursorItem Summoned: Light Globe #10292 |

## Q00922

**Durac** · say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/ecommons/Durac.lua)

NPC candidates 1100000

**Inputs** · hail / light

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/ecommons/Durac.lua#L3) \[light\] · Sup, Necro, presence, blessed, light, nerds, babe |
| event\_say · 4 | e.message:findi("light") | [L5 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/ecommons/Durac.lua#L5) Durac, Tranquility, memory, forms, light, hand • SummonCursorItem Summoned: Light Globe #10292 |

## Q00923

**Guard Reskin** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/ecommons/Guard_Reskin.lua)

NPC candidates 22066

Source text matches [T00774](../../zones/ecommons/t-ecommons.md#t00774). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00924

**Guard Tolus** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/ecommons/Guard_Tolus.lua)

NPC candidates 22035

Source text matches [T00775](../../zones/ecommons/t-ecommons.md#t00775). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00925

**Harley** · say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/ecommons/Harley.lua)

NPC candidates 1100011

**Inputs** · hail / who's a good boy

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/ecommons/Harley.lua#L3) woofs |
| event\_say · 4 | e.message:findi("who's a good boy") | [L5 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/ecommons/Harley.lua#L5) Harley, memory, forms, light, hand • SummonCursorItem Summoned: Light Globe #10292 |

## Q00926

**Jimble Woodentoe** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/ecommons/Jimble_Woodentoe.lua)

NPC candidates 22014

**Inputs** · hail

Source text matches [T00776](../../zones/ecommons/t-ecommons.md#t00776). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00927

**Lorisyn Oakwynd** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/ecommons/Lorisyn_Oakwynd.lua)

**Inputs** · hail / beast / report / poison / escape / planar disturbance / bloodsabers / reward

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "ww", 3600000 |
| event\_timer · - | — | unique\_spawn 22209, 0, 0, 3827, -428, -53.5, 225 |
| event\_timer · - | — | [L7 zone\_emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/ecommons/Lorisyn_Oakwynd.lua#L7) everything, distance, eerily, silent, heard |
| event\_say · 12 | e.message:findi("hail") | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/ecommons/Lorisyn_Oakwynd.lua#L13) \[beasts / planar disturbance\] · Beware, flame-orange, lycanthropes, disturbance, quantities, increased · warning |
| event\_say · 14 | e.message:findi("beast") | [L15 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/ecommons/Lorisyn_Oakwynd.lua#L15) \[reports\] · anything, werewolf, reports, almost, attack · conflict |
| event\_say · 16 | e.message:findi("report") | [L17 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/ecommons/Lorisyn_Oakwynd.lua#L17) \[poison\] · Fangbreakers, werewolves, contains, renowned, severely, werewolf |
| event\_say · 18 | e.message:findi("poison") | [L19 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/ecommons/Lorisyn_Oakwynd.lua#L19) \[escaped\] · Because, poison-tipped, fearsome, escaped, tracked, afraid · hunt |
| event\_say · 20 | e.message:findi("escape") | [L21 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/ecommons/Lorisyn_Oakwynd.lua#L21) \[reward\] · concoction, lumbering, approach, consider, already · request, gratitude, conflict |
| event\_say · 22 | e.message:findi("planar disturbance") | [L23 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/ecommons/Lorisyn_Oakwynd.lua#L23) \[Bloodsabers\] · Bloodsabers, Qeynos, Rumor, Strong, investigating, extraplanar, activities, werewolves, creatures · gratitude, conflict |
| event\_say · 24 | e.message:findi("bloodsabers") | [L25 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/ecommons/Lorisyn_Oakwynd.lua#L25) Normally, However, God, Disease, Magic, Druzzil, necromancers, erratically, worshippers, worshipping, strangely |
| event\_say · 26 | e.message:findi("reward") and player:GetFactionValue(NPC) \>= 1900 | [L27 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/ecommons/Lorisyn_Oakwynd.lua#L27) Praise, Tunare, Plaguebringer, Paladin, Marnek, Something, Planar, excursion, strangely, suffering, chanting, directly • SummonCursorItem Ghostly Bridle #31492 |
| event\_say · 29 | e.message:findi("reward") and player:GetFactionValue(NPC) \< 1900 | [L30 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/ecommons/Lorisyn_Oakwynd.lua#L30) While, contribute, consider, research, efforts, someone |
| event\_trade · 37 | ? #2662 | [L38 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/ecommons/Lorisyn_Oakwynd.lua#L38) lycanthropes, creatures, effective, against, applies · gratitude, conflict • QuestReward Darkwood Staff #6048 · XP 5000 · coin 0c 0s 0g 0p • Faction The Oakwynd Twins #20000 50 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q00928

**Pardor the Blessed** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/ecommons/Pardor_the_Blessed.lua)

NPC candidates 22074

**Inputs** · hail

Source text matches [T00777](../../zones/ecommons/t-ecommons.md#t00777). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00916

**S\`Dahg** · say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/ecommons/22512.lua)

NPC candidates 22512

**Inputs** · hail / nice

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/ecommons/22512.lua#L3) Dahg, Nice, nice', says |
| event\_say · 4 | e.message:findi("nice") | SummonCursorItem Cazic's Bad Touch #32001 |

## Q00929

**Sergeant Slate** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/ecommons/Sergeant_Slate.lua)

NPC candidates 22067

Source text matches [T00778](../../zones/ecommons/t-ecommons.md#t00778). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00930

**Speedz the Quickhand** · say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/ecommons/Speedz_the_Quickhand.lua)

NPC candidates 22506

**Inputs** · hail / light

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/ecommons/Speedz_the_Quickhand.lua#L3) \[light\] · chickens, brought, moment, really, light · request |
| event\_say · 4 | e.message:findi("light") | [L5 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/ecommons/Speedz_the_Quickhand.lua#L5) Speedz, Kabor, Project, al'kabor, memory, forms, light, hand • SummonCursorItem Summoned: Light Globe #10292 |


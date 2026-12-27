# Everfrost Peaks · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Arnis McLish](#q01043) · [Bryndin McMill](#q01044) · [Eichvul](#q01045) · [goblin lackey](#q01057) · [Iceberg](#q01046) · [Jarris O-Connor](#q01047) · [Karg IceBear](#q01048) · [Lich of Miragul](#q01049) · [Lorisyn Oakwynd](#q01050) · [Megan OReilly](#q01051) · [Snowflake](#q01052) · [Sulgar](#q01053) · [tainted wooly mammoth](#q01058) · [Talin ODonal](#q01054) · [Trankia](#q01055) · [Tundra Jack](#q01056)

## Q01043

**Arnis McLish** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/everfrost/Arnis_McLish.lua)

NPC candidates 30060

**Inputs** · hail / megan

Source text matches [T00888](../../zones/everfrost/t-everfrost.md#t00888). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01044

**Bryndin McMill** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/everfrost/Bryndin_McMill.lua)

NPC candidates 30059

**Inputs** · hail

Source text matches [T00889](../../zones/everfrost/t-everfrost.md#t00889). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01045

**Eichvul** · trade, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/everfrost/Eichvul.lua)

NPC candidates 30064

Source text matches [T00890](../../zones/everfrost/t-everfrost.md#t00890). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01057

**goblin lackey** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/everfrost/goblin_lackey.lua)

NPC candidates 30004

Source text matches [T00900](../../zones/everfrost/t-everfrost.md#t00900). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01046

**Iceberg** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/everfrost/Iceberg.lua)

NPC candidates 30062

**Inputs** · hail

Source text matches [T00891](../../zones/everfrost/t-everfrost.md#t00891). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01047

**Jarris O-Connor** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/everfrost/Jarris_O-Connor.lua)

NPC candidates 30500

**Inputs** · hail / truth / kerran / brother / druzzil / woman

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/everfrost/Jarris_O-Connor.lua#L3) fighting, inquiry, respond, wounds |
| event\_say · 4 | e.message:findi("truth") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/everfrost/Jarris_O-Connor.lua#L5) \[woman\] · Marr, According, Halls, Honor, Mithaniel, Truth, beautiful, resembled, platinum, redeemed, faintly · trade |
| event\_say · 6 | e.message:findi("kerran") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/everfrost/Jarris_O-Connor.lua#L7) Kerran, accosted, appeared, bandages, bleeding, couldn't |
| event\_say · 8 | e.message:findi("brother") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/everfrost/Jarris_O-Connor.lua#L9) Ervan, Halas, Truthbringer's, Mithaniel, Marr, expecting, firewood, probably, abandon, brother |
| event\_say · 10 | e.message:findi("druzzil") | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/everfrost/Jarris_O-Connor.lua#L11) God, Magic, Barbarians, Paladins, Show, Truth, destined, brother, friend, image, sign · question |
| event\_say · 12 | e.message:findi("woman") | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/everfrost/Jarris_O-Connor.lua#L13) Sorry, familiar, sorcerer, parts, rate · question |
| event\_trade · 19 | Greater Potion of Vigor #14425 | [L20 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/everfrost/Jarris_O-Connor.lua#L20) \[brother / Truth / injuries / undead Kerran\] · Marr's, Light, Truthbringer, Halas, Truth, Kerran, crumpled, evidence, injuries, arrived, brother · request, directions, gratitude • QuestReward 6 Hardboiled Eggs #998 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 22 | Book of Souls (Up Position) #997 + Potion of Stinging Wort #16476 + Token of Bravery #12144 + Token of Generosity #13865 | [L23 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/everfrost/Jarris_O-Connor.lua#L23) Jarris, You've, Halls, Honor, Soul, Fragment, Barbarian, Paladin, kindness, begins, grants, moment, passed · request, gratitude • [L25 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/everfrost/Jarris_O-Connor.lua#L25) Barbarian, Paladin, Halas, Mithaniel, Marr, Tribunal, worships, either, game, plus • QuestReward Soul Fragment of a Barbarian Paladin #500 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01048

**Karg IceBear** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/everfrost/Karg_IceBear.lua)

NPC candidates 30100

**Inputs** · hail / yes / pelt / werewolf / skin / claw

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/everfrost/Karg_IceBear.lua#L3) Karg, Clan, Icebear, Everfrost, Peaks, traveller, hunter, bears, polar, lone · greeting, question |
| event\_say · 4 | e.message:findi("yes") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/everfrost/Karg_IceBear.lua#L5) \[pelts\] · furnish, weather, cloaks, bears, pelts · hunt |
| event\_say · 6 | e.message:findi("pelt") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/everfrost/Karg_IceBear.lua#L7) 5, platinum, furnish, cloaks, measly, pieces · trade, question |
| event\_say · 8 | e.message:findi("werewolf") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/everfrost/Karg_IceBear.lua#L9) \[skin / claws\] · Werewolf, collected, claws, slain, years, seen · question |
| event\_say · 10 | e.message:findi("skin") | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/everfrost/Karg_IceBear.lua#L11) Amazing, 100, platinum, werewolf, managed, procure, hearty · trade, standing, question |
| event\_say · 12 | e.message:findi("claw") | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/everfrost/Karg_IceBear.lua#L13) 75, excellent, gauntlets, platinum, werewolf, craft · request, trade, question |
| event\_trade · - | — | [L19 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/everfrost/Karg_IceBear.lua#L19) rest · question |
| event\_trade · 21 | Polar Bear Skin #13761 + platinum 5 | [L22 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/everfrost/Karg_IceBear.lua#L22) Farewell, conditions, coldest, friend, cloak, polar • QuestReward Polar Bear Cloak #2912 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 24 | Werewolf Pelt #13714 + platinum 100 | [L25 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/everfrost/Karg_IceBear.lua#L25) Farewell, werewolves, journeys, crafted, friend, items • QuestReward Werewolf Skin Cloak #2401 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 28 | Werewolf Claws #13715 + platinum 75 | [L29 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/everfrost/Karg_IceBear.lua#L29) Farewell, werewolves, journeys, crafted, friend, items • QuestReward Lupine Claw Gauntlets #2402 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01049

**Lich of Miragul** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/everfrost/Lich_of_Miragul.lua)

NPC candidates 30093

**Inputs** · hail

Source text matches [T00893](../../zones/everfrost/t-everfrost.md#t00893). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01050

**Lorisyn Oakwynd** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/everfrost/Lorisyn_Oakwynd.lua)

**Inputs** · hail / beast / report / poison / escape / planar disturbance / bloodsabers / reward

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "ww", 3600000 |
| event\_timer · - | — | unique\_spawn 30244, 0, 0, 1012, -289, -62, 244 |
| event\_timer · - | — | [L7 zone\_emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/everfrost/Lorisyn_Oakwynd.lua#L7) everything, distance, eerily, silent, heard |
| event\_say · 11 | e.message:findi("hail") | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/everfrost/Lorisyn_Oakwynd.lua#L12) \[beasts / planar disturbance\] · Beware, flame-orange, lycanthropes, disturbance, quantities, increased · warning |
| event\_say · 13 | e.message:findi("beast") | [L14 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/everfrost/Lorisyn_Oakwynd.lua#L14) \[reports\] · anything, werewolf, reports, almost, attack · conflict |
| event\_say · 15 | e.message:findi("report") | [L16 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/everfrost/Lorisyn_Oakwynd.lua#L16) \[poison\] · Fangbreakers, werewolves, contains, renowned, severely, werewolf |
| event\_say · 17 | e.message:findi("poison") | [L18 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/everfrost/Lorisyn_Oakwynd.lua#L18) \[escaped\] · Because, poison-tipped, fearsome, escaped, tracked, afraid · hunt |
| event\_say · 19 | e.message:findi("escape") | [L20 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/everfrost/Lorisyn_Oakwynd.lua#L20) \[reward\] · concoction, lumbering, approach, consider, already · request, gratitude, conflict |
| event\_say · 21 | e.message:findi("planar disturbance") | [L22 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/everfrost/Lorisyn_Oakwynd.lua#L22) \[Bloodsabers\] · Bloodsabers, Qeynos, Rumor, Strong, investigating, extraplanar, activities, werewolves, creatures · gratitude, conflict |
| event\_say · 23 | e.message:findi("bloodsabers") | [L24 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/everfrost/Lorisyn_Oakwynd.lua#L24) Normally, However, God, Disease, Magic, Druzzil, necromancers, erratically, worshippers, worshipping, strangely |
| event\_say · 25 | e.message:findi("reward") and player:GetFactionValue(NPC) \>= 1900 | [L26 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/everfrost/Lorisyn_Oakwynd.lua#L26) Praise, Tunare, Plaguebringer, Paladin, Marnek, Something, Planar, excursion, strangely, suffering, chanting, directly • SummonCursorItem Ghostly Bridle #31492 |
| event\_say · 28 | e.message:findi("reward") and player:GetFactionValue(NPC) \< 1900 | [L29 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/everfrost/Lorisyn_Oakwynd.lua#L29) While, contribute, consider, research, efforts, someone |
| event\_trade · 36 | ? #2662 | [L37 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/everfrost/Lorisyn_Oakwynd.lua#L37) lycanthropes, creatures, effective, against, applies · gratitude, conflict • QuestReward Darkwood Staff #6048 · XP 5000 · coin 0c 0s 0g 0p • Faction The Oakwynd Twins #20000 50 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01051

**Megan OReilly** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/everfrost/Megan_OReilly.lua)

NPC candidates 30097

**Inputs** · hail / ivan's remains / dive for the remains

Source text matches [T00894](../../zones/everfrost/t-everfrost.md#t00894). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01052

**Snowflake** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/everfrost/Snowflake.lua)

NPC candidates 30049

**Inputs** · hail / megan

Source text matches [T00895](../../zones/everfrost/t-everfrost.md#t00895). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01053

**Sulgar** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/everfrost/Sulgar.lua)

NPC candidates 30065

**Inputs** · hail / runes / case / wheel

Source text matches [T00896](../../zones/everfrost/t-everfrost.md#t00896). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01058

**tainted wooly mammoth** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/everfrost/tainted_wooly_mammoth.lua)

NPC candidates 30002

Source text matches [T00901](../../zones/everfrost/t-everfrost.md#t00901). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01054

**Talin ODonal** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/everfrost/Talin_ODonal.lua)

NPC candidates 30108

**Inputs** · Hail

Source text matches [T00897](../../zones/everfrost/t-everfrost.md#t00897). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01055

**Trankia** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/everfrost/Trankia.lua)

NPC candidates 30068

**Inputs** · hail / avenge.\* brother

Source text matches [T00898](../../zones/everfrost/t-everfrost.md#t00898). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01056

**Tundra Jack** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/everfrost/Tundra_Jack.lua)

NPC candidates 30061

**Inputs** · hail / iceberg / permafrost / sweaty shirt / favorite meal / lion delight

Source text matches [T00899](../../zones/everfrost/t-everfrost.md#t00899). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.


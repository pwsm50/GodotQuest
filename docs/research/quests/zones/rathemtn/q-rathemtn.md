# Rathe Mountains · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a lesser spirit](#q04079) · [Abigail](#q04055) · [Blinde the Cutpurse](#q04056) · [Brother Zephyl](#q04057) · [corrupted hill giant](#q04080) · [Cynthia](#q04058) · [Darfumpel Zirubbel](#q04059) · [David](#q04060) · [Elisabeth](#q04061) · [Glaron the Wicked](#q04062) · [Hasten Bootstrutter](#q04063) · [Innkeep Serge](#q04064) · [Innkeep Troy](#q04065) · [Karam Dragonforge](#q04066) · [Kazzel D-Leryt](#q04067) · [Lianna Ferasa](#q04068) · [Marianna](#q04069) · [Nicholas](#q04070) · [Sentry Joanna](#q04071) · [Sir Edwin Motte](#q04072) · [Solvedi Aldeberan](#q04073) · [Tabien the Goodly](#q04074) · [tainted hill giant](#q04081) · [Thomas](#q04075) · [Tibrinn Ember](#q04076) · [Xenyari Lisariel](#q04077) · [Ytyrs the Reborn](#q04078)

## Q04079

**a lesser spirit** · say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rathemtn/a_lesser_spirit.lua)

NPC candidates 68251, 69149, 50306, 78211

**Inputs** · hail / yes / threatened my life / what are you \| who are you / know more

Source text matches [T03831](../../zones/rathemtn/t-rathemtn.md#t03831). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04055

**Abigail** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rathemtn/Abigail.lua)

NPC candidates 50237

**Inputs** · Hail / breastplate of ro

Source text matches [T03807](../../zones/rathemtn/t-rathemtn.md#t03807). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04056

**Blinde the Cutpurse** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rathemtn/Blinde_the_Cutpurse.lua)

NPC candidates 50058

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | spawn2 a\_lesser\_spirit · 50306, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## Q04057

**Brother Zephyl** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rathemtn/Brother_Zephyl.lua)

NPC candidates 50321

**Inputs** · hail / lost circle / interested monk / idol of zan fi / brother qwinn / code of the whistling fist / return the sash

Source text matches [T03809](../../zones/rathemtn/t-rathemtn.md#t03809). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04080

**corrupted hill giant** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rathemtn/corrupted_hill_giant.lua)

NPC candidates 50322

Source text matches [T03832](../../zones/rathemtn/t-rathemtn.md#t03832). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04058

**Cynthia** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rathemtn/Cynthia.lua)

NPC candidates 50268

**Inputs** · Hail

Source text matches [T03810](../../zones/rathemtn/t-rathemtn.md#t03810). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04059

**Darfumpel Zirubbel** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rathemtn/Darfumpel_Zirubbel.lua)

NPC candidates 50270

**Inputs** · hail / cut / repaired / hyacinth

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rathemtn/Darfumpel_Zirubbel.lua#L3) \[cut / repaired\] · Darfumpel, proprietor, repaired, jeweler, jewelry, assist · greeting, question · variable |
| event\_say · 4 | e.message:findi("cut") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rathemtn/Darfumpel_Zirubbel.lua#L5) However, extraordinary, exceptional, gemcutting, technique, arrogant · request, question |
| event\_say · 6 | e.message:findi("repaired") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rathemtn/Darfumpel_Zirubbel.lua#L7) Although, jewelry, mundane, nominal, repair, keep |
| event\_say · 8 | e.message:findi("hyacinth") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rathemtn/Darfumpel_Zirubbel.lua#L9) Quite, 1000, Provide, shattered, technique, hyacinth, platinum, destroy · hunt, trade, question |
| event\_trade · - | — | [L15 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rathemtn/Darfumpel_Zirubbel.lua#L15) requirement · question |
| event\_trade · 17 | Uncut Hyacinth #10191 + platinum 1000 | [L18 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rathemtn/Darfumpel_Zirubbel.lua#L18) dabbled, leave, necro, quite, since · standing, question • QuestReward Faceted Hyacinth #10192 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q04060

**David** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rathemtn/David.lua)

NPC candidates 50232

**Inputs** · hail / bracers of ro

Source text matches [T03812](../../zones/rathemtn/t-rathemtn.md#t03812). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04061

**Elisabeth** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rathemtn/Elisabeth.lua)

NPC candidates 50233

**Inputs** · hail / greaves of ro

Source text matches [T03813](../../zones/rathemtn/t-rathemtn.md#t03813). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04062

**Glaron the Wicked** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rathemtn/Glaron_the_Wicked.lua)

NPC candidates 50053

**Inputs** · hail / task

Source text matches [T03814](../../zones/rathemtn/t-rathemtn.md#t03814). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04063

**Hasten Bootstrutter** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rathemtn/Hasten_Bootstrutter.lua)

NPC candidates 50320

**Inputs** · hail / journeyman boot / rare trade / shadowed rapier / ring of the ancient

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rathemtn/Hasten_Bootstrutter.lua#L10) Stopped, Greet, Hmm, Speak, business, done · question |
| event\_say · 11 | e.message:findi("journeyman boot") | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rathemtn/Hasten_Bootstrutter.lua#L12) \[rare trade\] · Journeyman, Boots, Extra, disinigrate, taken, trade, feet, life · directions, question |
| event\_say · 13 | e.message:findi("rare trade") | [L14 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rathemtn/Hasten_Bootstrutter.lua#L14) \[Shadowed Rapier / Ring of the Ancients\] · Journeyman, Boots, Shadowed, Rapier, Ring, Ancients, Gold, 3250, Coins, things, three, trade, call · trade |
| event\_say · 15 | e.message:findi("shadowed rapier") | [L16 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rathemtn/Hasten_Bootstrutter.lua#L16) Shadowed, Men, Invisible, Seek, Rapier, appeared, return, haste, items, lands · request, directions |
| event\_say · 17 | e.message:findi("ring of the ancient") | [L18 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rathemtn/Hasten_Bootstrutter.lua#L18) Ancient, Long, Seek, ancients, cyclopes, crafted, cyclops, island · request, directions |
| event\_trade · 29 | Ring of the Ancients #12268 + Shadowed Rapier #7100 + platinum 325 | [L30 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rathemtn/Hasten_Bootstrutter.lua#L30) Journeyman, Boots, trade, fast, rich, wind • QuestReward Journeyman's Boots #2300 · XP 1250 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q04064

**Innkeep Serge** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rathemtn/Innkeep_Serge.lua)

NPC candidates 50254

**Inputs** · hail

Source text matches [T03816](../../zones/rathemtn/t-rathemtn.md#t03816). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04065

**Innkeep Troy** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rathemtn/Innkeep_Troy.lua)

NPC candidates 50253

**Inputs** · hail

Source text matches [T03817](../../zones/rathemtn/t-rathemtn.md#t03817). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04066

**Karam Dragonforge** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rathemtn/Karam_Dragonforge.lua)

NPC candidates 50269

**Inputs** · hail / smith / white dragonscale cloak / fiancee / wedding ring / present / red dragonscale armor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rathemtn/Karam_Dragonforge.lua#L3) \[smith\] · interested, materials, platemail, welcome, dragon · greeting |
| event\_say · 4>5 | e.message:findi("smith") → player:GetFactionValue(NPC) \>= 0 | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rathemtn/Karam_Dragonforge.lua#L6) \[white dragonscale cloak / red dragonscale armor\] · Dragon, dragonscale, interested, terrific, variants, colored |
| event\_say · 4>7 | e.message:findi("smith") → otherwise | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rathemtn/Karam_Dragonforge.lua#L8) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 10>11>12 | e.message:findi("white dragonscale cloak") → eq.is\_the\_scars\_of\_velious\_enabled() → player:GetFactionValue(NPC) \>= 0 | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rathemtn/Karam_Dragonforge.lua#L13) \[fiancee / wedding ring / present\] · Hrmmm, dragonscale, footwork, fashion, fiancee, neither · request, question |
| event\_say · 10>11>14 | e.message:findi("white dragonscale cloak") → eq.is\_the\_scars\_of\_velious\_enabled() → otherwise | [L15 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rathemtn/Karam_Dragonforge.lua#L15) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 10>17>18 | e.message:findi("white dragonscale cloak") → otherwise → player:GetFactionValue(NPC) \>= 0 | [L19 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rathemtn/Karam_Dragonforge.lua#L19) \[fiancee / wedding ring / present\] · Hrmmm, dragonscale, footwork, fashion, fiancee, neither · request, question |
| event\_say · 10>17>20 | e.message:findi("white dragonscale cloak") → otherwise → otherwise | [L21 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rathemtn/Karam_Dragonforge.lua#L21) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 24>25 | e.message:findi("fiancee") → player:GetFactionValue(NPC) \>= 0 | [L26 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rathemtn/Karam_Dragonforge.lua#L26) Long, Between, arm-wrestling, similarly, existing, colored, dwarven · directions, conflict |
| event\_say · 24>27 | e.message:findi("fiancee") → otherwise | [L28 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rathemtn/Karam_Dragonforge.lua#L28) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 30>31 | e.message:findi("wedding ring") → player:GetFactionValue(NPC) \>= 0 | [L32 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rathemtn/Karam_Dragonforge.lua#L32) anything, platinum, diamond, propose, wedding · trade |
| event\_say · 30>33 | e.message:findi("wedding ring") → otherwise | [L34 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rathemtn/Karam_Dragonforge.lua#L34) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 36>37 | e.message:findi("present") → player:GetFactionValue(NPC) \>= 0 | [L38 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rathemtn/Karam_Dragonforge.lua#L38) exquisitely, complement, necklace, platinum, sapphire · trade |
| event\_say · 36>39 | e.message:findi("present") → otherwise | [L40 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rathemtn/Karam_Dragonforge.lua#L40) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_say · 42>43 | e.message:findi("red dragonscale armor") → player:GetFactionValue(NPC) \>= 0 | [L44 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rathemtn/Karam_Dragonforge.lua#L44) Heck, 1000, returning, platinum, swirling, bargain, fiancee · request, trade, question |
| event\_say · 42>45 | e.message:findi("red dragonscale armor") → otherwise | [L46 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rathemtn/Karam_Dragonforge.lua#L46) Slime, Leave, blithering, talking, breath, common, decide · directions, standing, conflict, question · variable |
| event\_trade · 55 | player:GetFactionValue(NPC) \>= 0 and Red Dragon Scales #11622 + Vial of Swirling Smoke #14402 + platinum 1000 | [L56 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rathemtn/Karam_Dragonforge.lua#L56) Wonderful, Isn't, Love, Red, Dragonscale, Armor, Farewell, instantly, fiancee, grand, done · question • QuestReward Red Dragonscale Armor #11623 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 58 | player:GetFactionValue(NPC) \>= 0 and Platinum Diamond Wedding Ring #14707 + Black Sapphire Platinum Necklace #14703 + White Dragon Hide #9240 | [L59 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rathemtn/Karam_Dragonforge.lua#L59) dragonscale, exquisite, gorgeous, necklace, promised • QuestReward White Dragonscale Cloak #11603 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 61 | player:GetFactionValue(NPC) \>= 0 and Platinum Diamond Wedding Ring #14707 + Black Sapphire Platinum Necklace #14703 + White Dragon Scales #11602 | [L62 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rathemtn/Karam_Dragonforge.lua#L62) dragonscale, exquisite, gorgeous, necklace, promised • QuestReward White Dragonscale Cloak #11603 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q04067

**Kazzel D-Leryt** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rathemtn/Kazzel_D-Leryt.lua)

NPC candidates 50272

**Inputs** · hail / jeweler / darfumpel / blood of xenyari

Source text matches [T03819](../../zones/rathemtn/t-rathemtn.md#t03819). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04068

**Lianna Ferasa** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rathemtn/Lianna_Ferasa.lua)

NPC candidates 50262

**Inputs** · regis / killed

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("regis") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rathemtn/Lianna_Ferasa.lua#L5) \[killed\] · Regis, Zahal, Vile, enslaved, killed, love, soul, true |
| event\_say · 6 | e.message:findi("killed") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rathemtn/Lianna_Ferasa.lua#L7) North, Karana, Zahal, Regis, northern, killed, regis', flute, place · request, hunt, directions |
| event\_trade · 14 | Liannas Flute #13899 | [L15 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rathemtn/Lianna_Ferasa.lua#L15) setting, memory, spirit, alive, free · gratitude • QuestReward Icon of the Reverent #19010 · XP 1000 · coin 0c 0s 0g 0p |

## Q04069

**Marianna** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rathemtn/Marianna.lua)

NPC candidates 50076

**Inputs** · hail / vambraces of ro

Source text matches [T03821](../../zones/rathemtn/t-rathemtn.md#t03821). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04070

**Nicholas** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rathemtn/Nicholas.lua)

NPC candidates 50075

**Inputs** · hail / boots of ro / candle of bravery \| chalice of conquest \| orc remnant \| orc onslaught \| blue orc \| odd druid / candle of bravery \| chalice of conquest / orc remnant / orc onslaught / blue orc / odd druid

Source text matches [T03822](../../zones/rathemtn/t-rathemtn.md#t03822). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04071

**Sentry Joanna** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rathemtn/Sentry_Joanna.lua)

NPC candidates 50235

**Inputs** · hail / gauntlets of ro

Source text matches [T03823](../../zones/rathemtn/t-rathemtn.md#t03823). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04072

**Sir Edwin Motte** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rathemtn/Sir_Edwin_Motte.lua)

NPC candidates 50300

**Inputs** · hail

Source text matches [T03824](../../zones/rathemtn/t-rathemtn.md#t03824). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04073

**Solvedi Aldeberan** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rathemtn/Solvedi_Aldeberan.lua)

NPC candidates 50333

**Inputs** · hail / defilers

Source text matches [T03825](../../zones/rathemtn/t-rathemtn.md#t03825). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04074

**Tabien the Goodly** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rathemtn/Tabien_the_Goodly.lua)

NPC candidates 50276

**Inputs** · hail / task

Source text matches [T03826](../../zones/rathemtn/t-rathemtn.md#t03826). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04081

**tainted hill giant** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rathemtn/tainted_hill_giant.lua)

NPC candidates 50304

Source text matches [T03833](../../zones/rathemtn/t-rathemtn.md#t03833). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04075

**Thomas** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rathemtn/Thomas.lua)

NPC candidates 50236

**Inputs** · hail / helm of ro / seek the sacred molds / Lord Searfire / ronium

Source text matches [T03827](../../zones/rathemtn/t-rathemtn.md#t03827). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04076

**Tibrinn Ember** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rathemtn/Tibrinn_Ember.lua)

NPC candidates 50197

**Inputs** · hail / conflict

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rathemtn/Tibrinn_Ember.lua#L3) \[conflict\] · Tibrinn, Ember, Unkempt, Druid, Aid, polluters, conflict, against, forest, friend · gratitude |
| event\_say · 4 | e.message:findi("conflict") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rathemtn/Tibrinn_Ember.lua#L5) Grazhak, Berzerker, Slay, Mithril, Plated, Girth, King, Xorbb, Dispatch, Slime, Crystal, Staff, mountains, brothers · request, hunt, gratitude |
| event\_trade · 12 | Mithril Plated Girth #4310 + Slime Crystal Staff #6335 | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rathemtn/Tibrinn_Ember.lua#L13) reward, deeds, done · gratitude • QuestReward Sap Sheen Staff #6364 · XP 25000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q04077

**Xenyari Lisariel** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rathemtn/Xenyari_Lisariel.lua)

NPC candidates 50271

**Inputs** · hail / prickly pear

Source text matches [T03829](../../zones/rathemtn/t-rathemtn.md#t03829). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04078

**Ytyrs the Reborn** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/rathemtn/Ytyrs_the_Reborn.lua)

NPC candidates 50340

Source text matches [T03830](../../zones/rathemtn/t-rathemtn.md#t03830). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.


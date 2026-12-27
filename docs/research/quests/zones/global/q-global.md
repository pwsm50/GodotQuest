# global · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a boat](#q01557) · [A Mystic Voice](#q01553) · [a row boat](#q01558) · [Nexus Scion](#q01554) · [player](#q01559) · [Priest of Discord](#q01555) · [Priest of Order](#q01556) · [script init](#q01560)

## Q01557

**a boat** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/global/a_boat.lua)

NPC candidates 70030, 51053, 69063, 4058, 38068

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · - | — | stop\_timer "respawn" |
| event\_signal · - | — | set\_timer "checkuse", 60 |
| event\_timer · 11>12 | e.timer == "checkuse" → not NPC.Target | stop\_timer "checkuse" • set\_timer "respawn", 3600 |
| event\_timer · 17 | e.timer == "respawn" | depop |

## Q01553

**A Mystic Voice** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/global/A_Mystic_Voice.lua)

NPC candidates 86153, 54301, 118165, 13114, 38163

Source text matches [T01425](../../zones/global/t-global.md#t01425). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01558

**a row boat** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/global/a_row_boat.lua)

NPC candidates 98102, 37064, 4059

Source text matches [T01430](../../zones/global/t-global.md#t01430). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01554

**Nexus Scion** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/global/Nexus_Scion.lua)

NPC candidates 86098, 54177, 118086, 13060, 38065

**Inputs** · hail / journey to Luclin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/global/Nexus_Scion.lua#L3) \[journey to Luclin\] · Luclin, concentrate, journey, portal, chat, open · directions, greeting · variable |
| event\_say · 4 | e.message:findi("journey to Luclin") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/global/Nexus_Scion.lua#L5) Spires, Luclin, another, destroy, caught, circle, inside · request, hunt, directions, standing · variable • SummonCursorItem Spire Stone #19720 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01559

**player** · dialogue, shared · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/global/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_discover\_item · - | — | [L3 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/global/player.lua#L3) discovered · variable |

## Q01555

**Priest of Discord** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/global/Priest_of_Discord.lua)

NPC candidates 55158, 24103, 61071, 10132, 54063, 52046, 29085, 60049, 41096, 49015, 202340, 2034, 19116, 82500, 1501015, 22589

**Inputs** · name \| title / Hail / tome / read / rites / king / return / queen / reborn / challenges / solo / self found / self found classic / self found flex / hardcore / remove solo / remove self found classic / remove self found flex / remove hardcore / challenge

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 11 | e.message:findi("Hail") | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/global/Priest_of_Discord.lua#L12) \[Tome of Order and Discord / return\] · Order, Discord, Tome, Order's, restraints, confining, require, seeking, return · request, greeting, question · variable • [L13 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/global/Priest_of_Discord.lua#L13) \[king / queen / reborn\] · Discord, transcend, bindings, identity, yourself, reshape • [L14 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/global/Priest_of_Discord.lua#L14) \[challenges / rites / names\] · Earn, adventures, challenges, uncharted, inquire, reknown |
| event\_say · 15 | e.message:findi("tome") | [L16 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/global/Priest_of_Discord.lua#L16) \[like to read\] · Tome, Order, Discord, Tribunal, author's, warnings, pitiful, seventh, become · question |
| event\_say · 17 | e.message:findi("read") | [L18 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/global/Priest_of_Discord.lua#L18) Simply, Order, released, chains, return · request • SetPVP false • SummonCursorItem Tome of Order and Discord #18700 |
| event\_say · 21>22 | e.message:findi("rites") → player:IsSelfFound() == 1 or player:IsSoloOnly() == 1 | [L23 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/global/Priest_of_Discord.lua#L23) Secure, greatness, elements, guidance, arcane, energy · directions, trade |
| event\_say · 21>24 | e.message:findi("rites") → otherwise | [L25 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/global/Priest_of_Discord.lua#L25) certain, secrets, common, remain, veiled |
| event\_say · 27 | e.message:findi("king") | [L28 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/global/Priest_of_Discord.lua#L28) Vial, Swirling, Smoke, King, token · request • [L29 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/global/Priest_of_Discord.lua#L29) Completing, permanently, change, gender, quest • SummonCursorItem King #13992 |
| event\_say · 33 | e.message:findi("return") | [L35 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/global/Priest_of_Discord.lua#L35) Discord, Order, return, child, ways · request • SetPVP false |
| event\_say · 38 | e.message:findi("queen") | [L39 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/global/Priest_of_Discord.lua#L39) Vial, Swirling, Smoke, Queen, token · request • [L40 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/global/Priest_of_Discord.lua#L40) Completing, permanently, change, gender, quest • SummonCursorItem Queen #13993 |
| event\_say · 48>49 | player.Level == 1 → e.message:findi("challenges") | [L51 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/global/Priest_of_Discord.lua#L51) \[solo / self found / hardcore\] · additionally, interactions, interacting, permanently, unavailable · conflict • [L52 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/global/Priest_of_Discord.lua#L52) irreversible, immediately, completely, accepting, location |
| event\_say · 48>56 | player.Level == 1 → e.message:findi("solo") | [L57 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/global/Priest_of_Discord.lua#L57) friends, play, solo |
| event\_say · 48>61>62 | player.Level == 1 → player:IsSoloOnly() == 0 and e.message:findi("self found") → e.message:findi("self found classic") | [L65 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/global/Priest_of_Discord.lua#L65) classic, ruleset, found, using, game |
| event\_say · 48>61>66 | player.Level == 1 → player:IsSoloOnly() == 0 and e.message:findi("self found") → e.message:findi("self found flex") | [L69 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/global/Priest_of_Discord.lua#L69) ruleset, found, using, flex, game |
| event\_say · 48>61>70 | player.Level == 1 → player:IsSoloOnly() == 0 and e.message:findi("self found") → otherwise | [L71 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/global/Priest_of_Discord.lua#L71) \[self found classic / self found flex\] · Classic, Flex, grouping, original, players, ruleset, allows |
| event\_say · 48>75 | player.Level == 1 → e.message:findi("hardcore") | [L76 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/global/Priest_of_Discord.lua#L76) permanently, unavailable, character, along, death · conflict |
| event\_say · 86>90>91 | player.Class \>= 1 → player:IsSoloOnly() \> 0 and e.message:findi("remove solo") → confirmed | [L94 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/global/Priest_of_Discord.lua#L94) Solo, Self, Found, Classic, permanently, downgraded, classic', status, solo' |
| event\_say · 86>90>95 | player.Class \>= 1 → player:IsSoloOnly() \> 0 and e.message:findi("remove solo") → otherwise | [L96 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/global/Priest_of_Discord.lua#L96) Solo, Self, Found, Classic, permanently, challenge, downgrade, classic', solo' · question • [L97 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/global/Priest_of_Discord.lua#L97) \[correct\] · Repeat, continue, correct, message |
| event\_say · 86>102>103 | player.Class \>= 1 → player:IsSoloOnly() == 0 and player:IsSelfFound() == 1 and e.message:findi("remove self found classic") → confirmed | [L105 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/global/Priest_of_Discord.lua#L105) Self, Found, Classic, Flex, downgraded, challenge, classic', players, normal |
| event\_say · 86>102>106 | player.Class \>= 1 → player:IsSoloOnly() == 0 and player:IsSelfFound() == 1 and e.message:findi("remove self found classic") → otherwise | [L107 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/global/Priest_of_Discord.lua#L107) Self, Found, Classic, Flex, permanently, challenge, downgrade, classic', flex' · question • [L108 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/global/Priest_of_Discord.lua#L108) \[correct\] · Repeat, continue, correct, message |
| event\_say · 86>113>114 | player.Class \>= 1 → player:IsSoloOnly() == 0 and player:IsSelfFound() == 2 and e.message:findi("remove self found flex") → confirmed | [L116 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/global/Priest_of_Discord.lua#L116) Self, Found, Flex, challenge, removed, flex' |
| event\_say · 86>113>117 | player.Class \>= 1 → player:IsSoloOnly() == 0 and player:IsSelfFound() == 2 and e.message:findi("remove self found flex") → otherwise | [L118 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/global/Priest_of_Discord.lua#L118) Self, Found, Flex, permanently, character, normal, remove, return · request, question • [L119 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/global/Priest_of_Discord.lua#L119) \[correct\] · Repeat, continue, correct, message |
| event\_say · 86>124>125 | player.Class \>= 1 → player:IsHardcore() == 1 and e.message:findi("remove hardcore") → confirmed | [L127 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/global/Priest_of_Discord.lua#L127) Hardcore, challenge, hardcore', removed |
| event\_say · 86>124>128 | player.Class \>= 1 → player:IsHardcore() == 1 and e.message:findi("remove hardcore") → otherwise | [L129 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/global/Priest_of_Discord.lua#L129) Hardcore, permanently, hardcore', remove, status · question • [L130 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/global/Priest_of_Discord.lua#L130) \[correct\] · Repeat, continue, correct, message |
| event\_say · 136 | e.message:findi("challenge") and player.Level \> 1 | [L137 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/global/Priest_of_Discord.lua#L137) \[reborn / king / queen\] · Though, adventurer, challenges, interest, seasoned, become |
| event\_say · 140>141 | e.message:findi("challenge") and player.Class \>= 1 → player:IsHardcore() == 1 | [L142 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/global/Priest_of_Discord.lua#L142) \[remove hardcore\] · Softcore, character, hardcore, ruleset, change, remove |
| event\_say · 140>144 | e.message:findi("challenge") and player.Class \>= 1 → player:IsSoloOnly() == 1 | [L145 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/global/Priest_of_Discord.lua#L145) \[remove solo\] · Self, Found, Classic, character, ruleset, change, remove, solo |
| event\_say · 140>146 | e.message:findi("challenge") and player.Class \>= 1 → player:IsSelfFound() == 1 | [L147 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/global/Priest_of_Discord.lua#L147) \[remove self found classic\] · Self, Found, Flex, character, classic, ruleset, change, remove |
| event\_say · 140>148 | e.message:findi("challenge") and player.Class \>= 1 → player:IsSelfFound() == 2 | [L149 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/global/Priest_of_Discord.lua#L149) \[remove self found flex\] · Normal, character, ruleset, change, remove, found |
| event\_trade · 157 | Tome of Order and Discord #18700 | [L158 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/global/Priest_of_Discord.lua#L158) Discord, Order, Remember, opportunities, protection, turning, welcome, harmed · greeting • SetPVP true |
| event\_trade · 161 | Vial of Swirling Smoke #14402 + King #13992 |  |
| event\_trade · 163 | Vial of Swirling Smoke #14402 + Queen #13993 |  |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01556

**Priest of Order** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/global/Priest_of_Order.lua)

NPC candidates 22503

**Inputs** · Hail / union / reset

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("Hail") | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/global/Priest_of_Order.lua#L4) \[union\] · Order, Erollisi, Marr, Priests, adventurers, interested, ability, blessed, ordain · greeting, question · variable |
| event\_say · 5 | e.message:findi("union") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/global/Priest_of_Order.lua#L6) \[reset\] · Erollisi, compensation, temporarily, blessing, ceremony, marriage · gratitude |
| event\_say · 7 | e.message:findi("reset") and player:IsMarried() == false | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/global/Priest_of_Order.lua#L8) surname, reset |
| event\_say · 10>15 | otherwise → player:IsMarried() == true | [L16 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/global/Priest_of_Order.lua#L16) You're, already, eternal, married, hope, love |

## Q01560

**script init** · shared · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/global/script_init.lua)

See the source for control flow or shared behavior.


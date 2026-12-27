# Plane of Disease · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[A Planar Projection](#q03096) · [An Arachnae Maleveler](#q03097) · [An Arachnae Serioun](#q03098) · [Aramin the Spider Guardian](#q03094) · [Grimror Plaguebringer](#q03099) · [Grummus](#q03095) · [player](#q03101) · [Ratboss](#q03100) · [script init](#q03102)

## Q03096

**A Planar Projection** · say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/podisease/A_Planar_Projection.lua)

NPC candidates 205156, 221042, 208207, 200269, 214322, 214323, 214324, 220025, 207317, 212420, 218398

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1200000 |
| event\_timer · 21 | e.timer == "depop" | depop |
| event\_say · 31>33>35>36 | ProjectionEligibility.CanFlag(NPC, player) and flags \<= FLAG\_LIMIT → e.message:findi("hail") → qglobals.fuirstel → qglobals.fuirstel == "1" | [L37 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/podisease/A_Planar_Projection.lua#L37) Milyk, Fuirstel's, recognize, envelops, echoing, etheric, energy · request • [L39 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/podisease/A_Planar_Projection.lua#L39) character, received, flag • set\_global "fuirstel", "2", 5, "F" |
| event\_say · 31>33>35>36>42 | ProjectionEligibility.CanFlag(NPC, player) and flags \<= FLAG\_LIMIT → e.message:findi("hail") → qglobals.fuirstel → qglobals.fuirstel == "1" → qglobals.cl\_grummus | delete\_global "cl\_grummus" |
| event\_say · 31>33>46>47 | ProjectionEligibility.CanFlag(NPC, player) and flags \<= FLAG\_LIMIT → e.message:findi("hail") → otherwise → not qglobals.cl\_grummus | [L48 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/podisease/A_Planar_Projection.lua#L48) Planar, Projection, Grummus, Bertoxxulous, Deep, Push, bertoxxulous', pestilence, decaying, consume, travels · directions • [L50 Message](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/podisease/A_Planar_Projection.lua#L50) checklist, received, flag • set\_global "cl\_grummus", "1", 5, "F" |
| event\_say · 31>33>55 | ProjectionEligibility.CanFlag(NPC, player) and flags \<= FLAG\_LIMIT → e.message:findi("hail") → not qglobals.grummus | set\_global "grummus", "1", 5, "F" |

## Q03097

**An Arachnae Maleveler** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/podisease/An_Arachnae_Maleveler.lua)

NPC candidates 205157

Source text matches [T02861](../../zones/podisease/t-podisease.md#t02861). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03098

**An Arachnae Serioun** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/podisease/An_Arachnae_Serioun.lua)

NPC candidates 205158

Source text matches [T02862](../../zones/podisease/t-podisease.md#t02862). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03094

**Aramin the Spider Guardian** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/podisease/%23Aramin_the_Spider_Guardian.lua)

NPC candidates 205095

Source text matches [T02858](../../zones/podisease/t-podisease.md#t02858). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03099

**Grimror Plaguebringer** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/podisease/Grimror_Plaguebringer.lua)

NPC candidates 205000

**Inputs** · hail / stuff / big plan / help Grimror / dem tings

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 15 | eq.get\_data("pop\_alt\_access\_enabled") ~= "1" | [L16 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/podisease/Grimror_Plaguebringer.lua#L16) Dere, Grimror, anudder, figger, planes, sekret, homes |
| event\_say · 20 | e.message:findi("hail") | [L21 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/podisease/Grimror_Plaguebringer.lua#L21) Grimror, Maybe, alchemy, gadder, stuffs, stuff, gots · question · variable • [L21 say\_link](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/podisease/Grimror_Plaguebringer.lua#L21) stuffs, stuff |
| event\_say · 22 | e.message:findi("stuff") | [L23 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/podisease/Grimror_Plaguebringer.lua#L23) Zulort, Him, alchemy, gadder, stuffs, travel, lots · directions |
| event\_say · 24 | e.message:findi("big plan") | [L25 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/podisease/Grimror_Plaguebringer.lua#L25) Grimror, secrets, laughs, secret, gonna, keep · question |
| event\_say · 26 | e.message:findi("help Grimror") | [L27 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/podisease/Grimror_Plaguebringer.lua#L27) Dat • [L28 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/podisease/Grimror_Plaguebringer.lua#L28) Grimror, finushed, getting, compon, gonna, tings · question |
| event\_say · 29 | e.message:findi("dem tings") | [L30 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/podisease/Grimror_Plaguebringer.lua#L30) Grimror, Bile, Keel, Dere, Yuuz, moss-skeeterz, anyting, buggiez, freends, wurmiez · request |
| event\_trade · 36 | eq.get\_data("pop\_alt\_access\_enabled") ~= "1" | [L37 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/podisease/Grimror_Plaguebringer.lua#L37) Dere, Grimror, anudder, figger, planes, sekret, homes • return\_items NPC, player, e.trade |
| event\_trade · - | — | [L42 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/podisease/Grimror_Plaguebringer.lua#L42) Grimror, Dis, thupeed, four |
| event\_trade · 44 | Sengian Larvae Flesh #9290 + Generian Larvae Flesh #9291 + Scaevian Larvae Flesh #9292 + Harrion Larvae Flesh #9293 | [L45 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/podisease/Grimror_Plaguebringer.lua#L45) Yuuz, Grimror, Krypt, Deekay, Dunt, Dere, Bertoshulus, Grummus, Him, Dat, Guud, information, carefuul, anyting • QuestReward Bangle of Disease Warding #9294 · exp 1 |
| event\_trade · 44>48 | Sengian Larvae Flesh #9290 + Generian Larvae Flesh #9291 + Scaevian Larvae Flesh #9292 + Harrion Larvae Flesh #9293 → not player:KeyRingCheck(9294) | KeyRingAdd 9294 |
| event\_trade · 44>49 | Sengian Larvae Flesh #9290 + Generian Larvae Flesh #9291 + Scaevian Larvae Flesh #9292 + Harrion Larvae Flesh #9293 → not player:HasZoneFlag(200) | SetZoneFlag 200 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q03095

**Grummus** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/podisease/%23Grummus.lua)

NPC candidates 205091

See the source for control flow or shared behavior.

## Q03101

**player** · quest lead, shared · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/podisease/player.lua)

Source text matches [T02865](../../zones/podisease/t-podisease.md#t02865). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03100

**Ratboss** · encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/podisease/encounters/Ratboss.lua)

NPC candidates 205134

Source text matches [T02864](../../zones/podisease/t-podisease.md#t02864). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q03102

**script init** · shared · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/podisease/script_init.lua)

Source text matches [T02866](../../zones/podisease/t-podisease.md#t02866). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.


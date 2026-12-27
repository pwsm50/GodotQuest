# Castle of Mistmoore · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[an advisor](#i03857) · [an avenging caitiff](#i03858) · [Black Dire](#i03853) · [Eirod Haerod](#i03854) · [Nate](#i03855) · [Ssynthi](#i03856)

## I03857

**an advisor** · say · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistmoore/an_advisor.lua)

NPC candidates 59055

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | attack player.Name |
| event\_death\_complete · - | — | spawn2 Black\_Dire · 59129, 0, 0, -164, 89, -220.880005, 113 |

## I03858

**an avenging caitiff** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistmoore/an_avenging_caitiff.lua)

NPC candidates 59020

**Inputs** · hail / electrum-bladed wakizashi / mother / father

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistmoore/an_avenging_caitiff.lua#L7) electrum-bladed, wakizashi, avenging, caitiff, glares |
| event\_say · 8 | e.message:findi("electrum-bladed wakizashi") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistmoore/an_avenging_caitiff.lua#L9) Leave, existence, yourself, brought, mission, purpose · standing |
| event\_say · 10 | e.message:findi("mother") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistmoore/an_avenging_caitiff.lua#L11) Issis, Lord, Mistmoores, knowledge, employed, mother, named, maid |
| event\_say · 12 | e.message:findi("father") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistmoore/an_avenging_caitiff.lua#L13) Syncall, Lord, Mistmoores, fathers, butler, serves |
| event\_trade · 19 | Maid Issis Fang #10179 + Butler Syncalls Fang #10178 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistmoore/an_avenging_caitiff.lua#L21) Mother, Father, suffering, stronger, avenge, others, peace · hunt, directions, question • SummonItem Electrum-Bladed Wakizashi #5408 • AddEXP 5000 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03853

**Black Dire** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistmoore/Black_Dire.lua)

NPC candidates 59129

**Inputs** · hail / will not join \| Shaman

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5>6 | e.message:findi("hail") → player:Class() == "Shaman" | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistmoore/Black_Dire.lua#L7) \[Will you join\] · Mayong, Mistmoore, intelligence, unrewarding, existence, pleasures, brothers · standing, question · variable |
| event\_say · 5>8 | e.message:findi("hail") → otherwise | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistmoore/Black_Dire.lua#L9) greeting · variable |
| event\_say · 11 | e.message:findi("will not join") and player:Class() == "Shaman" | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistmoore/Black_Dire.lua#L12) Lord, Mistmoore, impressed, devotion, eternity, allowed, kitchen · conflict • attack player.Name |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03854

**Eirod Haerod** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistmoore/Eirod_Haerod.lua)

NPC candidates 59086

**Inputs** · hail / urgent matters / documents / from the Indigo Brotherhood / missing / war scripts

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| reject\_brotherhood\_claim · - | — | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistmoore/Eirod_Haerod.lua#L11) Leave, appropriate, brotherhood, certainly, presence, believe · standing |
| event\_say · 15 | e.message:findi("hail") | [L16 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistmoore/Eirod_Haerod.lua#L16) \[urgent matters\] · definitely, newcomer, matters, attend, brings · greeting, question · variable |
| event\_say · 17 | e.message:findi("urgent matters") | [L18 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistmoore/Eirod_Haerod.lua#L18) \[documents\] · Castle, Mistmoore, documents, important, charge |
| event\_say · 19 | e.message:findi("documents") | [L20 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistmoore/Eirod_Haerod.lua#L20) \[from the Indigo Brotherhood\] · Indigo, Brotherhood, documents, important, questions, wondering, anything |
| event\_say · 21 | e.message:findi("from the Indigo Brotherhood") | reject\_brotherhood\_claim reject\_brotherhood\_claim e |
| event\_say · 23>24 | e.message:findi("missing") → has\_brotherhood\_symbol(e) | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistmoore/Eirod_Haerod.lua#L25) \[war scripts\] · somewhere, terrible, believe, haven't, missing |
| event\_say · 23>26 | e.message:findi("missing") → otherwise | reject\_brotherhood\_claim reject\_brotherhood\_claim e |
| event\_say · 29>30 | e.message:findi("war scripts") → has\_brotherhood\_symbol(e) | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistmoore/Eirod_Haerod.lua#L31) Secret, Gerod, Brownie, Parts, investigation, documents, brought, haven't, present · request |
| event\_say · 29>32 | e.message:findi("war scripts") → otherwise | reject\_brotherhood\_claim reject\_brotherhood\_claim e |
| event\_trade · 40 | Symbol of the Brotherhood #21972 | [L41 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistmoore/Eirod_Haerod.lua#L41) \[Gerod's / missing\] · Gerod's, brotherhood, certainly, documents, unfounded, deliver · request, question • set\_global "EirodBrother", "1", 0, "F" |
| event\_trade · 43 | has\_brotherhood\_symbol(e) and (Brownie Parts #16579 + Brownie Parts #16579 or Brownie Torso #21973 + Brownie Torso #21973) | [L45 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistmoore/Eirod_Haerod.lua#L45) Firon, Dernkal, Neriak, Gerod, documents, sealed, hope · directions • SummonItem Sealed War Documents #21974 • delete\_global "EirodBrother" |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03855

**Nate** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistmoore/Nate.lua)

Empty file. No dialogue inferred.

## I03856

**Ssynthi** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistmoore/Ssynthi.lua)

NPC candidates 59154

**Inputs** · hail / warder of ro / service

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistmoore/Ssynthi.lua#L8) \[Warder of Ro / service\] · Ssynthi, Warder, service, simple · question |
| event\_say · 9 | e.message:findi("warder of ro") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistmoore/Ssynthi.lua#L10) Shadowed, Men, True, Flame, Solusek, renounced, brethren, follower, mindless, become |
| event\_say · 11 | e.message:findi("service") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistmoore/Ssynthi.lua#L12) Since, remember, against, coffin, flower, myself · request |
| event\_trade · 18 | Flower #14362 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/mistmoore/Ssynthi.lua#L19) Since, service, thought, reward, favor, offer · gratitude • SummonItem Scepter #14364 • Faction Temple of Solusek Ro #415 20 • Faction Shadowed Men #416 -20 • AddEXP 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |


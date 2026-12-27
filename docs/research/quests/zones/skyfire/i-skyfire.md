# Skyfire Mountains · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[91097](#i06524) · [Dragon Trigger](#i06522) · [Dry Sapara](#i06525) · [Enrid Ebonclaw](#i06526) · [Felia Goldenwing](#i06527) · [Jennus Lyklobar](#i06528) · [player](#i06529) · [Rithnok the Tormented](#i06523)

## I06524

**91097** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyfire/91097.lua)

Empty file. No dialogue inferred.

## I06522

**Dragon Trigger** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyfire/%2523Dragon_Trigger.lua)

Empty file. No dialogue inferred.

## I06525

**Dry Sapara** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyfire/Dry_Sapara.lua)

Empty file. No dialogue inferred.

## I06526

**Enrid Ebonclaw** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyfire/Enrid_Ebonclaw.lua)

Empty file. No dialogue inferred.

## I06527

**Felia Goldenwing** · trade, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyfire/Felia_Goldenwing.lua)

NPC candidates 91081

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 8 | Dull Sapphire #10632 | SummonItem Enchanted Sapphire #10619 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06528

**Jennus Lyklobar** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyfire/Jennus_Lyklobar.lua)

NPC candidates 91046

**Inputs** · hail / element of fire

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyfire/Jennus_Lyklobar.lua#L8) Fire, element · greeting, question |
| event\_say · 9 | e.message:findi("element of fire") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyfire/Jennus_Lyklobar.lua#L10) Torch, Elements, Rykas, blazing, burning, embers, gave, tome · request |
| event\_trade · 16 | Power of the Orb #18958 + Torch of the Elements #28007 + Blazing Wand #10376 + Burning Embers #28008 | [L17 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyfire/Jennus_Lyklobar.lua#L17) Fire, element, versed, guard, ways · request • SummonItem Element of Fire #28009 • AddEXP 3000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06529

**player** · shared, empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyfire/player.lua)

Empty file. No dialogue inferred.

## I06523

**Rithnok the Tormented** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/skyfire/%2523Rithnok_the_Tormented.lua)

NPC candidates 91193

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1800 \* 1000 |
| event\_combat · 6 | e.joined | CastSpell 13536, NPC.Target.ID |
| event\_timer · 12 | e.timer=="depop" | depop |


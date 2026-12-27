# Sleeper's Tomb · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[128040](#i06602) · [an ancient sentry](#i06607) · [Bittles the Lost](#i06590) · [Ferrin Q-Nyil](#i06591) · [Frael](#i06603) · [Jobana Du-Ata](#i06592) · [Jonas Levlellen](#i06593) · [Kal t-Ven](#i06594) · [Kerafyrm](#i06595) · [Kerafyrm](#i06596) · [Kildrukaun the Ancient](#i06597) · [Paldar Bladesoul](#i06604) · [player](#i06608) · [Sorren Dentral](#i06598) · [Tjudawos the Ancient](#i06599) · [Ulessa Bladesoul](#i06605) · [Ulessa the Insane](#i06606) · [Vyskudra the Ancient](#i06600) · [Zeixshi-Kar the Ancient](#i06601)

## I06602

**128040** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sleeper/128040.lua)

Empty file. No dialogue inferred.

## I06607

**an ancient sentry** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sleeper/an_ancient_sentry.lua)

NPC candidates 128203, 128101

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_slay · - | — | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sleeper/an_ancient_sentry.lua#L6) performed, intruder, stopped · conflict |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06590

**Bittles the Lost** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sleeper/%2523Bittles_the_Lost.lua)

Empty file. No dialogue inferred.

## I06591

**Ferrin Q-Nyil** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sleeper/%2523Ferrin_Q-Nyil.lua)

Empty file. No dialogue inferred.

## I06603

**Frael** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sleeper/Frael.lua)

NPC candidates 3490000

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi('hail') | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sleeper/Frael.lua#L4) Drink, draught, quietly, credit, friend, grades |

## I06592

**Jobana Du-Ata** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sleeper/%2523Jobana_Du-Ata.lua)

Empty file. No dialogue inferred.

## I06593

**Jonas Levlellen** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sleeper/%2523Jonas_Levlellen.lua)

Empty file. No dialogue inferred.

## I06594

**Kal t-Ven** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sleeper/%2523Kal_t-Ven.lua)

Empty file. No dialogue inferred.

## I06595

**Kerafyrm** · dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sleeper/%2523Kerafyrm.lua)

NPC candidates 128089

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_global "p99\_sleeper\_departure", "1", 3, "F" |
| event\_spawn · - | — | set\_timer "depart", 20000 |
| event\_timer · 16 | e.timer == "depart" | [L18 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sleeper/%2523Kerafyrm.lua#L18) free • stop\_timer "depart" • start 28600 |

## I06596

**Kerafyrm** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sleeper/%2523Kerafyrm_.lua)

Empty file. No dialogue inferred.

## I06597

**Kildrukaun the Ancient** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sleeper/%2523Kildrukaun_the_Ancient.lua)

Empty file. No dialogue inferred.

## I06604

**Paldar Bladesoul** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sleeper/Paldar_Bladesoul.lua)

Empty file. No dialogue inferred.

## I06608

**player** · dialogue, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sleeper/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_enter\_zone · - | — | [L4 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sleeper/player.lua#L4) Frael, Psst, Over, Soft, undisturbed, draughts, whispers, friend, softer |

## I06598

**Sorren Dentral** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sleeper/%2523Sorren_Dentral.lua)

Empty file. No dialogue inferred.

## I06599

**Tjudawos the Ancient** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sleeper/%2523Tjudawos_the_Ancient.lua)

Empty file. No dialogue inferred.

## I06605

**Ulessa Bladesoul** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sleeper/Ulessa_Bladesoul.lua)

Empty file. No dialogue inferred.

## I06606

**Ulessa the Insane** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sleeper/Ulessa_the_Insane.lua)

Empty file. No dialogue inferred.

## I06600

**Vyskudra the Ancient** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sleeper/%2523Vyskudra_the_Ancient.lua)

Empty file. No dialogue inferred.

## I06601

**Zeixshi-Kar the Ancient** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sleeper/%2523Zeixshi-Kar_the_Ancient.lua)

Empty file. No dialogue inferred.


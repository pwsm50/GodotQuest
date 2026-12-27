# Nektulos Forest · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Captain N-Farre](#i04067) · [checkpoint ten](#i04066) · [First Fragment of Igok](#i04065) · [Grom Shives](#i04068) · [Guard E-tru](#i04069) · [Hetha V-Syph](#i04070) · [Kamidra Voragone](#i04071) · [Master Whoopal](#i04072) · [player](#i04078) · [Sergeant C-Orm](#i04073) · [Slarin K-Vekn](#i04074) · [Travis Two Tone](#i04075) · [Venenzi Oberzendi](#i04076) · [Vol T-Vke](#i04077)

## I04067

**Captain N-Farre** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nektulos/Captain_N-Farre.lua)

NPC candidates 25026

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| class\_insult · - | — | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nektulos/Captain_N-Farre.lua#L6-L10) Norrath, affront, always, insult, senses, worst · request · variable |
| event\_combat · 14 | e.joined | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nektulos/Captain_N-Farre.lua#L15) Time · conflict · variable |
| event\_aggro · - | — | class\_insult class\_insult e |

## I04066

**checkpoint ten** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nektulos/%2523checkpoint_ten.lua)

Empty file. No dialogue inferred.

## I04065

**First Fragment of Igok** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nektulos/%2523First_Fragment_of_Igok.lua)

NPC candidates 25057

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3>4 | e.message:findi("hail") → player:HasItem(63118) | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nektulos/%2523First_Fragment_of_Igok.lua#L5) See source • SummonItem ? #63127 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04068

**Grom Shives** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nektulos/Grom_Shives.lua)

Empty file. No dialogue inferred.

## I04069

**Guard E-tru** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nektulos/Guard_E-tru.lua)

NPC candidates 25142

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| class\_insult · - | — | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nektulos/Guard_E-tru.lua#L6-L10) Norrath, affront, always, insult, senses, worst · request · variable |
| event\_combat · 14 | e.joined | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nektulos/Guard_E-tru.lua#L15) Time · conflict · variable |
| event\_aggro · - | — | class\_insult class\_insult e |

## I04070

**Hetha V-Syph** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nektulos/Hetha_V-Syph.lua)

NPC candidates 25112

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "try\_sit", 5000 |
| event\_timer · 9 | e.timer == "try\_sit" | SetAppearance 1 |
| event\_death\_complete · - | — | stop\_timer "try\_sit" |

## I04071

**Kamidra Voragone** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nektulos/Kamidra_Voragone.lua)

NPC candidates 25105

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nektulos/Kamidra_Voragone.lua#L5) greeting · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04072

**Master Whoopal** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nektulos/Master_Whoopal.lua)

NPC candidates 25130, 25392

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 8 | Leatherfoot Raider Orders #18957 | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nektulos/Master_Whoopal.lua#L9) gratitude, assaults, constant, supplies, getting • Faction Mayor Gubbin #286 1 • Faction Storm Reapers #355 1 • Faction Merchants of Rivervale #292 1 • Faction Unkempt Druids #324 -1 • AddEXP 100 • GiveCash 0, 1, 0, 0 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04078

**player** · shared, empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nektulos/player.lua)

Empty file. No dialogue inferred.

## I04073

**Sergeant C-Orm** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nektulos/Sergeant_C-Orm.lua)

NPC candidates 25115

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| class\_insult · - | — | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nektulos/Sergeant_C-Orm.lua#L6-L10) Norrath, affront, always, insult, senses, worst · request · variable |
| event\_combat · 14 | e.joined | [L15 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nektulos/Sergeant_C-Orm.lua#L15) Time · conflict · variable |
| event\_aggro · - | — | class\_insult class\_insult e |

## I04074

**Slarin K-Vekn** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nektulos/Slarin_K-Vekn.lua)

NPC candidates 25101

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "try\_sit", 5000 |
| event\_timer · 9 | e.timer == "try\_sit" | SetAppearance 1 |
| event\_death\_complete · - | — | stop\_timer "try\_sit" |

## I04075

**Travis Two Tone** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nektulos/Travis_Two_Tone.lua)

NPC candidates 25063

**Inputs** · hail / mail \| deliver \| interested \| freeport / interested / deliver \| freeport

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nektulos/Travis_Two_Tone.lua#L7) \[interested / mail\] · League, Antonican, Bards, delivering, interested, helping, mail · greeting, question · variable |
| event\_say · 8 | e.message:findi("mail") and not e.message:findi("deliver") and not e.message:findi("interested") and not e.message:findi("freeport") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nektulos/Travis_Two_Tone.lua#L9) \[interested\] · League, Antonican, Bards, adventurers, interested, travelers, messages, central · trade, question |
| event\_say · 10 | e.message:findi("interested") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nektulos/Travis_Two_Tone.lua#L11) \[deliver / Freeport\] · Freeport, messages, deliver, needs, mail · request, directions, question |
| event\_say · 12 | e.message:findi("deliver") or e.message:findi("freeport") | [L13 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nektulos/Travis_Two_Tone.lua#L13) Felisity, Starbright, Freeport, compensate, troubles, letter, guild, bard · request, directions • SummonItem Bardic Letter (Freeport) #18158 |

## I04076

**Venenzi Oberzendi** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nektulos/Venenzi_Oberzendi.lua)

NPC candidates 25113

**Inputs** · hail / master / reagents / task

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 7 | e.message:findi("hail") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nektulos/Venenzi_Oberzendi.lua#L8) \[master\] · Can't, gathering, reagents, master · question |
| event\_say · 9 | e.message:findi("master") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nektulos/Venenzi_Oberzendi.lua#L10) Kazen, Fecae, Lake, Rathetear, necromancer, yourself, travel, fancy, study · directions |
| event\_say · 11 | e.message:findi("reagents") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nektulos/Venenzi_Oberzendi.lua#L12) project, working, master |
| event\_say · 13 | e.message:findi("task") | [L14 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nektulos/Venenzi_Oberzendi.lua#L14) Slay, Najena, reagents, earned, looks, robes, down · request, hunt, gratitude |
| event\_trade · 20 | Symbol of the Apprentice #20642 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nektulos/Venenzi_Oberzendi.lua#L21) \[task\] · consider, reagents, giving, master, serve • AddEXP 500 • SummonItem Twisted Symbol of the Apprentice #20643 |
| event\_trade · 25 | player:HasItem(20643) and Flowing Black Robe #1320 | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nektulos/Venenzi_Oberzendi.lua#L26) Don't, reagents, forget, lapdog, symbol · request, gratitude • AddEXP 500 • SummonItem Rolling Stone Moss #20649 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04077

**Vol T-Vke** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nektulos/Vol_T-Vke.lua)

NPC candidates 25109

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · - | — | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nektulos/Vol_T-Vke.lua#L5) Neriak, Troll, Try, unharmed, watchful, assault, welcome, guests · greeting · variable |


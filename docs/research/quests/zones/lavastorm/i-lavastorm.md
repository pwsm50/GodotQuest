# Lavastorm Mountains · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a fire sprite](#i03803) · [Eejag](#i03799) · [goblin runner](#i03804) · [goblin scout](#i03805) · [Ruathey](#i03797) · [Ruathey](#i03800) · [Sir Lindeal](#i03798) · [Symbell Sunara](#i03801) · [Tizina](#i03802)

## I03803

**a fire sprite** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lavastorm/a_fire_sprite.lua)

NPC candidates 27113, 27136

**Inputs** · hail / challenge eejag

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lavastorm/a_fire_sprite.lua#L5) \[I challenge Eejag\] · Eejag, challenge, ignores |
| event\_say · 6 | e.message:findi("challenge eejag") | unique\_spawn Eejag · 27119, 0, 0, 298, 1037, -60, 0 • depop\_with\_timer |

## I03799

**Eejag** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lavastorm/Eejag.lua)

NPC candidates 27119

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity NPC.X-50, NPC.X+50, NPC.Y-50, NPC.Y+50 |
| event\_spawn · - | — | [L5 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lavastorm/Eejag.lua#L5) Celestial, Fist, challenging, challenger, challenge, crushing, imbecile · question |
| event\_enter · 9 | player:Class() == "Monk" | attack player.Name |

## I03804

**goblin runner** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lavastorm/goblin_runner.lua)

NPC candidates 27139

Source text matches [T02317](../../zones/lavastorm/t-lavastorm.md#t02317). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I03805

**goblin scout** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lavastorm/goblin_scout.lua)

NPC candidates 27138

Source text matches [T02318](../../zones/lavastorm/t-lavastorm.md#t02318). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I03797

**Ruathey** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lavastorm/%2523Ruathey.lua)

NPC candidates 27063, 27166

**Inputs** · hail / sword / bag

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lavastorm/%2523Ruathey.lua#L7) greeting · variable |
| event\_say · 9 | e.message:findi("sword") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lavastorm/%2523Ruathey.lua#L10) \[bag\] · Amstaf, Gather, Amstaf's, Scroll, Blade, Nobility, throughout, noblemans, actually, ability, dismiss · request |
| event\_say · 11 | e.message:findi("bag") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lavastorm/%2523Ruathey.lua#L12) Ghoul's, Heart, Karanas, While, Najena, mentioned, caverns, dwarven, goblins, rumored · request • SummonItem Nobleman's Bag #17878 |
| event\_say · 11>14 | e.message:findi("bag") → qglobals\["Ruathey"\] ~= nil | delete\_global "Ruathey" |
| event\_trade · 23 | Note to Ruathey #2417 | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lavastorm/%2523Ruathey.lua#L24) \[sword\] · Llara, Amstaf, Though, looking, recover, friend, spoken, wasn't · request, directions • set\_global "Ruathey", "ghoul", 0, "D30" • QuestReward none · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03800

**Ruathey** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lavastorm/Ruathey.lua)

NPC candidates 27063, 27166

**Inputs** · hail / sword / bag

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lavastorm/Ruathey.lua#L7) greeting · variable |
| event\_say · 8 | e.message:findi("sword") | [L9 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lavastorm/Ruathey.lua#L9) \[bag\] · Amstaf, Gather, Amstaf's, Scroll, Blade, Nobility, throughout, noblemans, actually, ability, dismiss · request |
| event\_say · 10 | e.message:findi("bag") | [L11 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lavastorm/Ruathey.lua#L11) Ghoul's, Heart, Karanas, While, Najena, mentioned, caverns, dwarven, goblins, rumored · request • SummonItem Nobleman's Bag #17878 |
| event\_trade · 18 | Note to Ruathey #2417 | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lavastorm/Ruathey.lua#L19) \[sword\] · Llara, Amstaf, Though, looking, recover, friend, spoken, wasn't · request, directions |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03798

**Sir Lindeal** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lavastorm/%2523Sir_Lindeal.lua)

NPC candidates 27125, 27167

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | start 500 |

## I03801

**Symbell Sunara** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lavastorm/Symbell_Sunara.lua)

NPC candidates 27074

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lavastorm/Symbell_Sunara.lua#L5) greeting · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03802

**Tizina** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lavastorm/Tizina.lua)

NPC candidates 27153, 27018

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | gold 50 | [L6 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/lavastorm/Tizina.lua#L6) Since, Tarn, Visilin, High, bloodstone, library, gloves, given, magic · request, trade • QuestReward Enchanted Gloves #2354 · XP 1 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |


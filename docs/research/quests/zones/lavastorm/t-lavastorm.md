# Lavastorm Mountains · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a fire sprite](#t02316) · [Eejag](#t02314) · [goblin runner](#t02317) · [goblin scout](#t02318) · [Ruathey](#t02313) · [Tizina](#t02315)

## T02316

**a fire sprite** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lavastorm/a_fire_sprite.lua)

NPC candidates 27113

**Inputs** · hail / challenge eejag

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lavastorm/a_fire_sprite.lua#L3) ignores |
| event\_say · 4 | e.message:findi("challenge eejag") | unique\_spawn Eejag · 27119, 0, 0, 298, 1037, -60, 0 • depop\_with\_timer |

## T02314

**Eejag** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lavastorm/Eejag.lua)

NPC candidates 27119

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity NPC.X-50, NPC.X+50, NPC.Y-50, NPC.Y+50 |
| event\_spawn · - | — | [L3 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lavastorm/Eejag.lua#L3) Celestial, Fist, challenging, challenger, challenge, crushing, imbecile · question |
| event\_enter · 7 | player:Class() == "Monk" | attack player.Name |

## T02317

**goblin runner** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lavastorm/goblin_runner.lua)

NPC candidates 27129

See the source for control flow or shared behavior.

## T02318

**goblin scout** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lavastorm/goblin_scout.lua)

NPC candidates 27003

See the source for control flow or shared behavior.

## T02313

**Ruathey** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lavastorm/%23Ruathey.lua)

NPC candidates 27063

**Inputs** · hail / sword / bag

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lavastorm/%23Ruathey.lua#L5) greeting · variable |
| event\_say · 7>8 | qglobals\["Ruathey"\] ~= nil → e.message:findi("sword") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lavastorm/%23Ruathey.lua#L9) \[bag\] · Amstaf, Gather, Amstaf's, Scroll, Blade, Nobility, throughout, noblemans, actually, ability, dismiss · request |
| event\_say · 7>10 | qglobals\["Ruathey"\] ~= nil → e.message:findi("bag") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lavastorm/%23Ruathey.lua#L11) Ghoul's, Heart, Karanas, While, Najena, mentioned, caverns, dwarven, goblins, rumored · request • SummonCursorItem Nobleman's Bag #17878 • delete\_global "Ruathey" |
| event\_trade · 21 | Note to Ruathey #2417 | [L22 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lavastorm/%23Ruathey.lua#L22) \[sword\] · Llara, Amstaf, Though, looking, recover, friend, spoken, wasn't · request, directions • set\_global "Ruathey", "ghoul", 0, "D30" • QuestReward none · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02315

**Tizina** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lavastorm/Tizina.lua)

NPC candidates 27018

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | gold 50 | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lavastorm/Tizina.lua#L6) Since, Tarn, Visilin, High, bloodstone, library, gloves, given, magic · request, trade • QuestReward Enchanted Gloves #2354 · XP 1 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |


# Marus Seru · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[A Hand of Seru](#t02423) · [Gerak Jelin](#t02424) · [Legionnaire Marais](#t02422) · [Reothe](#t02425)

## T02423

**A Hand of Seru** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mseru/A_Hand_of_Seru.lua)

NPC candidates 168086, 168102, 168103

**Inputs** · hail / arena / leave

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mseru/A_Hand_of_Seru.lua#L3) greeting · variable |
| event\_say · 4 | e.message:findi("arena") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mseru/A_Hand_of_Seru.lua#L5) Sanctus, Seru, throughout, gladiator, coliseum, glorious, events · directions |
| event\_say · 6 | e.message:findi("leave") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mseru/A_Hand_of_Seru.lua#L7) Vigulum, leave, city, free, pass, stop · standing |

## T02424

**Gerak Jelin** · say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mseru/Gerak_Jelin.lua)

NPC candidates 168013

**Inputs** · hail / sister is worried / good news

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mseru/Gerak_Jelin.lua#L3) Try, anymore, hearing, people, scared, gasps · question |
| event\_say · 4 | e.message:findi("sister is worried") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mseru/Gerak_Jelin.lua#L5) \[good news\] · Surely, Hand, definately, difficult, constant, emotions, removed · conflict, question |
| event\_say · 6 | e.message:findi("good news") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mseru/Gerak_Jelin.lua#L7) Yeah, mention, anyone, chance, exiled, letter · request • SummonCursorItem Tattered Letter #6269 |

## T02422

**Legionnaire Marais** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mseru/%23Legionnaire_Marais.lua)

NPC candidates 168009

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 600000 |
| event\_timer · 6 | e.timer == "depop" | depop\_with\_timer |
| event\_timer · 8 | e.timer == "die" | depop\_with\_timer |
| event\_say · 14 | e.message:findi("hail") | [L15 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mseru/%23Legionnaire_Marais.lua#L15) Corporal, Donfeld, wearily, looks · question |
| event\_trade · 22 | torn half of a note #18332 | [L23 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mseru/%23Legionnaire_Marais.lua#L23) Marais, careful, finally, someone, allows, relief · warning, conflict • QuestReward Marais' Notes #18334 + Marais' Notes #18333 • set\_timer "die", 10000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02425

**Reothe** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mseru/Reothe.lua)

NPC candidates 168034

**Inputs** · bregun dorey / supplies

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("bregun dorey") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mseru/Reothe.lua#L5) \[supplies\] · Bregun, Dorey, Question, supplies, getting, probing, running, always |
| event\_say · 6 | e.message:findi("supplies") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mseru/Reothe.lua#L7) Bark, Potions, Spring, Crystal, Harvest, Sanctus, Seru, Recuso, prosecuted, giving, headed, last · trade |
| event\_trade · 14 | Bark Potion #14519 + Bark Potion #14519 + Spring Crystal #14512 + Harvest Crystal #14511 | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mseru/Reothe.lua#L15) Bregun, Lair, Netherbians, heading, injured, towards, vaguely, recall • QuestReward exp 1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |


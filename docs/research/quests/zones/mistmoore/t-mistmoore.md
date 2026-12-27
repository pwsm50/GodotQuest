# Castle of Mistmoore · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[an advisor](#t02403) · [an avenging caitiff](#t02404) · [Black Dire](#t02401) · [player](#t02405) · [Ssynthi](#t02402)

## T02403

**an advisor** · say, dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mistmoore/an_advisor.lua)

NPC candidates 59055

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mistmoore/an_advisor.lua#L3) House, Mistmoore, Enjoy, insubordination, nauseating, vengeance, impudent, outrage · directions, standing • attack player.Name |
| event\_death\_complete · - | — | unique\_spawn Black\_Dire · 59129, 0, 0, -165, 90, -221, 56 |

## T02404

**an avenging caitiff** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mistmoore/an_avenging_caitiff.lua)

NPC candidates 59020

**Inputs** · hail / electrum-bladed wakizashi / mother / father / purpose / made you / different

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mistmoore/an_avenging_caitiff.lua#L3) electrum-bladed, wakizashi, glares, bared, draws |
| event\_say · 4 | e.message:findi("electrum-bladed wakizashi") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mistmoore/an_avenging_caitiff.lua#L5) Leave, existence, yourself, brought, mission, purpose · standing |
| event\_say · 6 | e.message:findi("mother") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mistmoore/an_avenging_caitiff.lua#L7) Issis, Lord, Mistmoore's, knowledge, employed, mother, named, maid |
| event\_say · 8 | e.message:findi("father") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mistmoore/an_avenging_caitiff.lua#L9) Syncall, Lord, Mistmoore's, father's, butler, serves |
| event\_say · 10 | e.message:findi("purpose") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mistmoore/an_avenging_caitiff.lua#L11) vampires, mission, revenge, avenge, exile · hunt |
| event\_say · 12 | e.message:findi("made you") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mistmoore/an_avenging_caitiff.lua#L13) Both, Mistmoore, Nine, immortality, discovered, generation, different, bestowed |
| event\_say · 14 | e.message:findi("different") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mistmoore/an_avenging_caitiff.lua#L15) Since, However, Mistmoore, attributes, corrupted, prevailed, accursed, banished · hunt, conflict |
| event\_trade · 22 | Maid Issis Fang #10179 + Butler Syncalls Fang #10178 | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mistmoore/an_avenging_caitiff.lua#L23) Mother, Father, suffering, stronger, avenge, others, peace · hunt, directions, question • QuestReward Electrum-Bladed Wakizashi #5408 · XP 50000 · coin 0c 0s 0g 0p • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02401

**Black Dire** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mistmoore/Black_Dire.lua)

NPC candidates 59129

**Inputs** · hail / will not join

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 2100000 |
| event\_timer · - | — | depop\_with\_timer |
| event\_say · 11>12 | player:GetFaction(NPC) \< 3 → e.message:findi("hail") | [L13 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mistmoore/Black_Dire.lua#L13) \[Will you join\] · Mayong, Mistmoore, intelligence, unrewarding, existence, pleasures, brothers · standing, question · variable |
| event\_say · 11>14 | player:GetFaction(NPC) \< 3 → e.message:findi("will not join") | [L15 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mistmoore/Black_Dire.lua#L15) Lord, Mistmoore, impressed, devotion, eternity, allowed, kitchen · conflict • attack player.Name |
| event\_say · 18 | otherwise | [L19 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mistmoore/Black_Dire.lua#L19) dedication, discuss, matters, cause, prove |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T02405

**player** · shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mistmoore/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_click\_door · 5 | door\_id == 5 | OpenDoors OpenDoors e, entity\_list, door\_id, 7, 9 |

## T02402

**Ssynthi** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mistmoore/Ssynthi.lua)

NPC candidates 59154

**Inputs** · hail / warder of ro / service

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mistmoore/Ssynthi.lua#L5) \[Warder of Ro / service\] · Ssynthi, Warder, service, simple · question |
| event\_say · 6 | e.message:findi("warder of ro") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mistmoore/Ssynthi.lua#L7) Shadowed, Men, True, Flame, Solusek, renounced, brethren, follower, mindless, become |
| event\_say · 8 | e.message:findi("service") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mistmoore/Ssynthi.lua#L9) Since, remember, against, coffin, flower, myself · request |
| event\_trade · 16 | A Flower #14362 | [L17 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/mistmoore/Ssynthi.lua#L17) Since, service, thought, reward, favor, offer · gratitude • Faction Temple of Solusek Ro #415 1 • Faction Shadowed Men #416 -1 • QuestReward A Scepter #14364 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |


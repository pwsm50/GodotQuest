# The Estate of Unrest · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Khrix Fritchoff](#t05427) · [Khrixs Abomination](#t05428) · [Serra](#t05429)

## T05427

**Khrix Fritchoff** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/unrest/Khrix_Fritchoff.lua)

NPC candidates 63082

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · - | — | [L2 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/unrest/Khrix_Fritchoff.lua#L2) Close, hiding, door, fool, gone, spot · request, standing, conflict |
| event\_trade · 8 | Greater Lightstone #10400 | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/unrest/Khrix_Fritchoff.lua#L9) uncontrollable, abomination, destroying, creation, powerful · standing • Faction Dark Reflection #238 1 • Faction Eldritch Collective #245 -1 • Faction Gem Choppers #255 -1 • Faction Deepmuses #240 -1 • unique\_spawn Khrixs\_Abomination · 63111, 0, 0, 60, 622, 20, 0 • QuestReward none · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T05428

**Khrixs Abomination** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/unrest/Khrixs_Abomination.lua)

NPC candidates 63111

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1200000 |
| event\_timer · - | — | depop |

## T05429

**Serra** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/unrest/Serra.lua)

NPC candidates 63029

**Inputs** · hail / something / doll \| yes / note

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/unrest/Serra.lua#L3) \[something\] · home, lost · greeting, question |
| event\_say · 4 | e.message:findi("something") | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/unrest/Serra.lua#L5) birthday, leave, doll, hurt · request, standing, question |
| event\_say · 6 | e.message:findi("doll") or e.message:findi("yes") | [L7 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/unrest/Serra.lua#L7) remember, claps, goody, hands, gave |
| event\_say · 8 | e.message:findi("note") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/unrest/Serra.lua#L9) leave, place, hope · directions, standing, question • SummonCursorItem Ripped Qeynos Bards Guild Flyer #20374 |
| event\_trade · 17 | Mechanical Doll #20370 | [L18 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/unrest/Serra.lua#L18) Baenar, Serra, Bye, understand, begins, father, dolly, fade · request, gratitude, standing • QuestReward Note for Baenar #20371 · XP 0 · coin 0c 0s 0g 0p • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |


# Mines of Nurga · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a sleeping ogre](#t02625)

## T02625

**a sleeping ogre** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nurga/a_sleeping_ogre.lua)

NPC candidates 107101

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "appearance", 1000 |
| event\_timer · - | — | stop\_timer "appearance" |
| event\_timer · - | — | SetAppearance 3 |
| event\_say · 12 | e.message:findi("hail") | [L13 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nurga/a_sleeping_ogre.lua#L13) continues, sleeping, snorts |
| event\_trade · 19 | Breath of Gwan #1685 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/nurga/a_sleeping_ogre.lua#L21) Gwan, Eejag, perseverance, destruction, hot-headed, challenge, impatient · hunt, question • SetAppearance 0 • AddToHateList player, 1 • spawn2 Trunt · 107000, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |


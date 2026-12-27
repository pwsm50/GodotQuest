# Mines of Nurga · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a sleeping ogre](#i04262) · [Trunt](#i04261)

## I04262

**a sleeping ogre** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nurga/a_sleeping_ogre.lua)

NPC candidates 107101, 107179

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "appearance", 1000 |
| event\_timer · - | — | stop\_timer "appearance" |
| event\_timer · - | — | SetAppearance 3 |
| event\_say · 12 | e.message:findi("hail") | [L13 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nurga/a_sleeping_ogre.lua#L13) continues, gibberish, sleeping, asleep, snorts · variable |
| event\_trade · 19 | Breath of Gwan #1685 | [L21 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nurga/a_sleeping_ogre.lua#L21) Gwan, Eejag, perseverance, destruction, hot-headed, challenge, impatient · hunt, question • SetAppearance 0 • spawn2 Trunt · 107161, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I04261

**Trunt** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/nurga/Trunt.lua)

NPC candidates 107161

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | attack player.Name |


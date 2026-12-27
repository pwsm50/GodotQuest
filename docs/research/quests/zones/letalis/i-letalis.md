# Mons Letalis · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Drema Young](#i03806) · [Drema Young](#i03807) · [Elemental Essence of Earth](#i03808) · [player](#i03809)

## I03806

**Drema Young** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/letalis/%2523Drema_Young.lua)

NPC candidates 169126

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 6 | qglobals\["paladin\_epic"\] ~= nil and qglobals\["paladin\_epic"\] \>= "4" and ? #69945 | [L7 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/letalis/%2523Drema_Young.lua#L7) Uuuurgh, Crystal, Drema, fingerbone, reaches, receive, breaks, groans • SummonItem ? #69946 |
| event\_trade · 10 | qglobals\["paladin\_epic"\] ~= nil and qglobals\["paladin\_epic"\] \>= "5" and ? #69949 | [L11 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/letalis/%2523Drema_Young.lua#L11) torment · variable • unique\_spawn Drema\_Young · 169128, 0, 0, -1278, 825, 0, 0 • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I03807

**Drema Young** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/letalis/Drema_Young.lua)

NPC candidates 169126

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1800 \* 1000 |
| event\_timer · 6 | e.timer=="depop" | depop |
| event\_death · - | — | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/letalis/Drema_Young.lua#L12) Avenge, Vampire, defeating, insidious, releasing · hunt, gratitude |

## I03808

**Elemental Essence of Earth** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/letalis/Elemental_Essence_of_Earth.lua)

NPC candidates 169127

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 30\*60\*1000 |
| event\_combat · 6 | e.joined | set\_timer "avapower", 35\*1000 • set\_timer "bury", 30\*1000 • set\_timer "wave", 12\*1000 |
| event\_timer · 14 | e.timer=="depop" | depop |
| event\_timer · 16 | e.timer=="avapower" | CastSpell 808, NPC.Target.ID |
| event\_timer · 18 | e.timer=="bury" | CastSpell 5001, NPC.Target.ID |
| event\_timer · 20 | e.timer=="wave" | CastSpell 4493, NPC.Target.ID |

## I03809

**player** · quest lead, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/letalis/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_enter\_zone · 4 | qglobals\["mage\_epic\_earth1"\] == "1" and qglobals\["earth\_ess\_respawn1"\] == nil and not el:IsMobSpawnedByNpcTypeID(169127) | unique\_spawn Elemental\_Essence\_of\_Earth · 169127, 0, 0, 291, 241, 203, 140 • set\_global "earth\_ess\_respawn1", "1", 2, "H2" |
| event\_loot · 11>13 | NPC:Class() == "Magician" and e.item.ID == 19087 → qglobals\["mage\_epic\_earth1"\] == "1" and qglobals\["mage\_epic\_letalis"\] == nil | spawn2 a\_chest · 283157, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_global "mage\_epic\_letalis", "1", 5, "F" |


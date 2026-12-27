# anguish · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Oshimai Spirit of the High Air](#i00458) · [player](#i00461) · [script init](#i00462) · [Vangl\`s Focus](#i00460) · [Yuisaha](#i00459) · [zone status](#i00463)

## I00458

**Oshimai Spirit of the High Air** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/anguish/%2523Oshimai_Spirit_of_the_High_Air.lua)

NPC candidates 317113

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | [L3 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/anguish/%2523Oshimai_Spirit_of_the_High_Air.lua#L3) Oshimai, High, Air, Heartwood, Blade, Globe, Discordant, Energy, guardian, sensing, device, rescue, spirit · request, gratitude |
| event\_spawn · - | — | set\_timer "depop", 30\*60\*1000 |
| event\_timer · 8 | e.timer=="depop" | depop |
| event\_trade · 16 | qglobals\["ranger\_epic"\] == "8" and ? #62647 + Globe of Discordant Energy #47100 + ? #62627 | [L17 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/anguish/%2523Oshimai_Spirit_of_the_High_Air.lua#L17) Everyone, Oshimai, High, Air, strength, animate, gathers, present, better · gratitude • [L21 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/anguish/%2523Oshimai_Spirit_of_the_High_Air.lua#L21) 10, ability, gained, points • set\_global "ranger\_epic", "9", 5, "F" • QuestReward ? #62649 · exp 50000 • set\_timer "depop", 15\*1000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00461

**player** · dialogue, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/anguish/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_click\_door · 3>4 | door\_id == 61 → not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(317002) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(317003) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(317004) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(317005) | MovePCInstance 317, instance\_id, 504, 4729, 277.6, 0 • SetEntityVariable "clicked\_up", "1" • signal Overlord\_Mata\_Muram · 317109, 1 |
| event\_click\_door · 3>12 | door\_id == 61 → otherwise | [L13 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/anguish/player.lua#L13) presence, doesn't, react, seal |
| event\_click\_door · 17>18 | door\_id == 57 or door\_id ==58 or door\_id ==59 or door\_id ==60 → eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(317107) | [L19 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/anguish/player.lua#L19) firmly, shield, holds, magic, magus |

## I00462

**script init** · shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/anguish/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter 'keldovan' |
| file · - | — | load\_encounter 'jelvan' |
| file · - | — | load\_encounter 'ture' |
| file · - | — | load\_encounter 'hanvar' |
| file · - | — | load\_encounter 'amv' |
| file · - | — | load\_encounter 'omm' |
| file · - | — | load\_encounter 'augs' |

## I00460

**Vangl\`s Focus** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/anguish/317108.lua)

NPC candidates 317108

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 50, xloc + 50, yloc - 50, yloc + 50 |
| event\_enter · - | — | [L8 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/anguish/317108.lua#L8) approaches, creature, trembles, energy, living |

## I00459

**Yuisaha** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/anguish/%2523Yuisaha.lua)

NPC candidates 317115

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | [L2 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/anguish/%2523Yuisaha.lua#L2) Yuisaha, thunderstorm, thundering, breaking, rescuing, reviving · request, gratitude |
| event\_spawn · - | — | set\_timer "depop", 15000 |
| event\_timer · - | — | depop |

## I00463

**zone status** · dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/anguish/zone_status.lua)

NPC candidates 317116

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | [L24 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/anguish/zone_status.lua#L24) Keldovan, Harrier |
| file · - | — | [L28 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/anguish/zone_status.lua#L28) Arch, Magus, Vangl |
| file · - | — | [L29 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/anguish/zone_status.lua#L29) Overlord, Mata, Muram |
| file · - | — | [L30 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/anguish/zone_status.lua#L30) Lower, Globe, Discordant, Energy |
| file · - | — | [L31 stored text](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/anguish/zone_status.lua#L31) Upper, Globe, Discordant, Energy |
| event\_spawn · 63 | expedition.valid | setup\_lockouts setup\_lockouts expedition |
| Spawn\_keldovan · - | — | unique\_spawn Keldovan\_the\_Harrier · 317005, 0, 0, -301, 702, -201, 128 |
| Spawn\_jelvan · - | — | unique\_spawn Jelvan · 317004, 0, 0, -256, 2100, -121, 0 |
| Spawn\_ture · - | — | unique\_spawn Ture · 317003, 0, 0, 610, 3381, -12, 260 |
| Spawn\_hanvar · - | — | unique\_spawn Warden\_Hanvar · 317002, 0, 0, 424, 4389, 222, 128 |
| Spawn\_omm · - | — | unique\_spawn Arch\_Magus\_Vangl · 317107, 0, 0, 366, 4886, 278, 0 |
| Spawn\_omm · - | — | unique\_spawn Overlord\_Mata\_Muram · 317109, 0, 0, 507, 4969, 296.5, 254 |
| Check\_lorb · 107>109 | not expedition:HasLockout(LOWER\_GLOBE\_EVENT) → expedition:HasLockout(KELDOVAN\_EVENT) and expedition:HasLockout(JELVAN\_EVENT) | AddLockout AddLockout Anguish\_Lockouts\[1\] |
| Check\_lorb · 107>109>112 | not expedition:HasLockout(LOWER\_GLOBE\_EVENT) → expedition:HasLockout(KELDOVAN\_EVENT) and expedition:HasLockout(JELVAN\_EVENT) → lockout\_name == KELDOVAN\_EVENT | spawn2 Orb\_of\_Discordant\_Energy · 317087, 0, 0, -301, 702, -201, 0 |
| Check\_lorb · 107>109>115 | not expedition:HasLockout(LOWER\_GLOBE\_EVENT) → expedition:HasLockout(KELDOVAN\_EVENT) and expedition:HasLockout(JELVAN\_EVENT) → lockout\_name == JELVAN\_EVENT | AddItem Globe of Discordant Energy #47100 · 1 |
| Check\_uorb · 129>131 | not expedition:HasLockout(UPPER\_GLOBE\_EVENT) → expedition:HasLockout(TURE\_EVENT) and expedition:HasLockout(HANVAR\_EVENT) | AddLockout AddLockout Anguish\_Lockouts\[2\] |
| Check\_uorb · 129>131>134 | not expedition:HasLockout(UPPER\_GLOBE\_EVENT) → expedition:HasLockout(TURE\_EVENT) and expedition:HasLockout(HANVAR\_EVENT) → lockout\_name == TURE\_EVENT | spawn2 Orb\_of\_Discordant\_Energy · 317087, 0, 0, 610, 3381, -12, 0 |
| Check\_uorb · 129>131>137 | not expedition:HasLockout(UPPER\_GLOBE\_EVENT) → expedition:HasLockout(TURE\_EVENT) and expedition:HasLockout(HANVAR\_EVENT) → lockout\_name == HANVAR\_EVENT | spawn2 Orb\_of\_Discordant\_Energy · 317087, 0, 0, 478, 4390, 209, 0 |
| Check\_amv\_chest · 156 | otherwise | unique\_spawn Ornate\_Chest · 317112, 0, 0, 366, 4886, 278, 0 |
| Spawn\_augs · 219 | mob\_in\_list | spawn2 list\_named\[i\]\[1\], grid, 0, list\_named\[i\]\[3\], list\_named\[i\]\[4\], list\_named\[i\]\[5\], list\_named\[i\]\[6\] |
| Spawn\_augs · 221 | otherwise | spawn2 #a\_lightning\_warrior\_commander · 317076, grid, 0, list\_named\[i\]\[3\], list\_named\[i\]\[4\], list\_named\[i\]\[5\], list\_named\[i\]\[6\] |
| AddLockout · 232>234 | expedition.valid → lockout\_name == AMV\_EVENT | Check\_amv\_chest Check\_amv\_chest expedition, lockout\_duration |
| AddLockout · 232>236>244 | expedition.valid → otherwise → lockout\_name == REPLAY\_EVENT | Spawn\_augs Spawn\_augs |
| AddLockout · 232>236>247 | expedition.valid → otherwise → lockout\_name == KELDOVAN\_EVENT or lockout\_name == JELVAN\_EVENT | Check\_lorb Check\_lorb expedition, lockout\_name |
| AddLockout · 232>236>249 | expedition.valid → otherwise → lockout\_name == TURE\_EVENT or lockout\_name == HANVAR\_EVENT | Check\_uorb Check\_uorb expedition, lockout\_name |
| event\_signal · 257 | e.signal == 999999 | depop\_all 317122 • depop\_all 317114 • depop\_all 317123 • depop\_all 317117 • unique\_spawn Overlords\_Chest · 317124, 0, 0, 506, 4822, 278, 512 |
| event\_signal · 257>264 | e.signal == 999999 → math.random(100) \<= 10 | unique\_spawn Orb\_of\_Discordant\_Energy · 317087, 0, 0, 507, 4969, 296.5, 254 |
| event\_signal · 268 | Anguish\_Lockouts\[e.signal\] ~= nil | AddLockout AddLockout Anguish\_Lockouts\[e.signal\] |


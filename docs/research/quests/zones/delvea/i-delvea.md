# delvea · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a drake egg](#i01136) · [lava rock](#i01137) · [script init](#i01138) · [Stonemaw](#i01135)

## I01136

**a drake egg** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/delvea/a_drake_egg.lua)

NPC candidates 341093, 341131

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 16 | roll \>= 15 | spawn2 eq.ChooseRandom(341091,341085,341092,341087), 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## I01137

**lava rock** · quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/delvea/lava_rock.lua)

NPC candidates 341132

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death · 7 | roll \>= 50 | spawn2 eq.ChooseRandom(341091,341085,341092,341087), 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |
| event\_death · 10>11 | otherwise → not added\_loot | AddItem ? #56023 · 1 |

## I01138

**script init** · shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/delvea/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · 2 | version == instance\_version.lavaspinners\_lair\_grounding\_the\_drakes | load\_encounter "grounding\_the\_drakes" |
| file · 4 | version == instance\_version.lavaspinners\_lair\_treasure\_hunting | load\_encounter "lavaspinner\_hunting" |
| file · 6 | version == instance\_version.lavaspinners\_lair\_infested | load\_encounter "infested" |
| file · 8 | version == instance\_version.lavaspinners\_lair\_forbins\_elixir | load\_encounter "forbins\_elixir" |
| file · 10 | version == instance\_version.lavaspinners\_lair\_the\_drake\_menace | load\_encounter "the\_drake\_menace" |
| file · 12 | version == instance\_version.lavaspinners\_lair\_diving\_for\_lavarocks | load\_encounter "diving\_for\_lavarocks" |
| file · 14 | version == instance\_version.lavaspinners\_lair\_a\_halflings\_greed | load\_encounter "a\_halflings\_greed" |
| file · 16 | version == instance\_version.lavaspinners\_lair\_lavaspinners\_locals | load\_encounter "lavaspinners\_locals" |
| file · 18 | version == instance\_version.lavaspinners\_lair\_volkaras\_bite | load\_encounter "volkaras\_bite" |

## I01135

**Stonemaw** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/delvea/Stonemaw.lua)

NPC candidates 341041

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(341060) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(341061) and not eq.get\_entity\_list():IsMobSpawnedByNpcTypeID(341062) | spawn2 Magma · 341060, 0, 0, -1151, 1044, 26.10, 253 • spawn2 Molten · 341061, 0, 0, -1190, 1001, 26.10, 253 • spawn2 Smolder · 341062, 0, 0, -1197, 1039, 26.10, 253 |
| event\_combat · 6 | otherwise | set\_timer "depop", 600 \* 1000 |
| event\_timer · - | — | stop\_timer "depop" |
| event\_timer · - | — | depop\_all 341060 |
| event\_timer · - | — | depop\_all 341061 |
| event\_timer · - | — | depop\_all 341062 |


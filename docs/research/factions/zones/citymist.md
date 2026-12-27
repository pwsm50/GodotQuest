# The City of Mist · factions

[All zones](../zones.md) · [Faction directory](../factions.md) · [How to read the tables](../method.md)

TAKP · 33 placed NPC types · 4 faction-related files. A dash means no nonzero change was found. The list includes gated spawns.

## Kill outcomes

| NPC | Level | Group | Primary faction | Player standing changes | Quest or switch |
|---|---:|---:|---|---|---|
| a black reaver #90005 | 50 | 79 | [KOS 5017](../profiles/5000.md#faction-5017) | — |  |
| a black reaver #90007 | 50 | 79 | [KOS 5017](../profiles/5000.md#faction-5017) | — |  |
| a black reaver #90008 | 50 | 79 | [KOS 5017](../profiles/5000.md#faction-5017) | — |  |
| a black reaver #90009 | 50 | 79 | [KOS 5017](../profiles/5000.md#faction-5017) | — |  |
| a fog golem #90127 | 39 | 79 | [KOS 5017](../profiles/5000.md#faction-5017) | — |  |
| a haze golem #90133 | 33 | 79 | [KOS 5017](../profiles/5000.md#faction-5017) | — |  |
| a human skeleton #90000 | 41 | 79 | [KOS 5017](../profiles/5000.md#faction-5017) | — |  |
| a mist golem #90056 | 42 | 79 | [KOS 5017](../profiles/5000.md#faction-5017) | — |  |
| a phantom #90048 | 39 | 79 | [KOS 5017](../profiles/5000.md#faction-5017) | — |  |
| a phantom #90177 | 40 | 79 | [KOS 5017](../profiles/5000.md#faction-5017) | — |  |
| a shadow #90044 | 34 | 79 | [KOS 5017](../profiles/5000.md#faction-5017) | — |  |
| a shadow #90175 | 33 | 79 | [KOS 5017](../profiles/5000.md#faction-5017) | — |  |
| a vapor golem #90023 | 36 | 79 | [KOS 5017](../profiles/5000.md#faction-5017) | — |  |
| a wraith #90083 | 43 | 79 | [KOS 5017](../profiles/5000.md#faction-5017) | — |  |
| a wraith #90179 | 43 | 79 | [KOS 5017](../profiles/5000.md#faction-5017) | — |  |
| an apparition #90091 | 36 | 79 | [KOS 5017](../profiles/5000.md#faction-5017) | — |  |
| an apparition #90181 | 36 | 79 | [KOS 5017](../profiles/5000.md#faction-5017) | — |  |
| an army behemoth #90146 | 42 | 79 | [KOS 5017](../profiles/5000.md#faction-5017) | — |  |
| Captain of the Guard #90001 | 33 | 79 | [KOS 5017](../profiles/5000.md#faction-5017) | — |  |
| greater plaguebone #90154 | 39 | 79 | [KOS 5017](../profiles/5000.md#faction-5017) | — |  |
| greater plaguebone #90185 | 39 | 79 | [KOS 5017](../profiles/5000.md#faction-5017) | — |  |
| greater spurbone #90101 | 36 | 79 | [KOS 5017](../profiles/5000.md#faction-5017) | — |  |
| greater spurbone #90183 | 36 | 79 | [KOS 5017](../profiles/5000.md#faction-5017) | — |  |
| greater war boned skeleton #90143 | 42 | 79 | [KOS 5017](../profiles/5000.md#faction-5017) | — |  |
| gyrating goo #90003 | 39 | 79 | [KOS 5017](../profiles/5000.md#faction-5017) | — |  |
| gyrating goo #90006 | 43 | 79 | [KOS 5017](../profiles/5000.md#faction-5017) | — |  |
| gyrating goo #90100 | 36 | 79 | [KOS 5017](../profiles/5000.md#faction-5017) | — |  |
| Lhranc #90002 | 60 | 637 | [Truespirit 404](../profiles/0400.md#faction-404) | — | [T00492](../../quests/zones/citymist/t-citymist.md#t00492) |
| plaguebone skeleton #90173 | 33 | 79 | [KOS 5017](../profiles/5000.md#faction-5017) | — |  |
| plaguebone skeleton #90187 | 33 | 79 | [KOS 5017](../profiles/5000.md#faction-5017) | — |  |
| spectral courier #90165 | 35 | 79 | [KOS 5017](../profiles/5000.md#faction-5017) | — |  |
| spurbone skeleton #90017 | 31 | 79 | [KOS 5017](../profiles/5000.md#faction-5017) | — |  |
| Wraith of Jaxion #90004 | 45 | 79 | [KOS 5017](../profiles/5000.md#faction-5017) | — |  |

## Quest and encounter references

The rows below are alternatives or separate call sites. Follow the linked file for dialogue and ordering. Expressions containing rank use the script rank scale.

### Lhranc · T00492

[Quest record](../../quests/zones/citymist/t-citymist.md#t00492) · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/citymist/Lhranc.lua)

- event\_trade 18>19 · player:GetFactionValue(NPC) \>= -58 → Corrupted Ghoulbane #14367 + Heart of the Innocent #14368 + Head of the Valiant #14369 + Will of Innoruuk #14370 → **Truespirit +10 (L21)**
- Standing checks · L3 player:GetFaction(NPC) \< 7 • L18 player:GetFactionValue(NPC) \>= -58

### Lord Rak-Ashiir · T00485

[Quest record](../../quests/zones/citymist/t-citymist.md#t00485) · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/citymist/%23Lord_Rak-Ashiir.lua)

- event\_trade 20>21 · Child's Tear #1673 → player:GetFactionValue(NPC) \>= 1800 → **Truespirit +100 (L23)**
- Standing checks · L6 e.timer == "faction" • L12 player:GetFactionValue(NPC) \< 1800 and player:Admin() \< 80 • L21 Child's Tear #1673 → player:GetFactionValue(NPC) \>= 1800

### Marl Kastane · T00486

[Quest record](../../quests/zones/citymist/t-citymist.md#t00486) · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/citymist/%23Marl_Kastane.lua)

- event\_trade 18 · Lhranc's Token #14384 → **Truespirit -53 (L20)**
- Standing checks · L9 e.message:findi("hail") → player:GetFaction(NPC) \< 7

### Neh-Ashiir · T00487

[Quest record](../../quests/zones/citymist/t-citymist.md#t00487) · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/citymist/%23Neh-Ashiir.lua)

- event\_trade 4 · player:GetFactionValue(NPC) \>= 800 and Engraved Ring #1681 → **Truespirit +100 (L6)**
- Standing checks · L4 player:GetFactionValue(NPC) \>= 800 and Engraved Ring #1681


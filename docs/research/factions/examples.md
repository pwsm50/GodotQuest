# Worked faction traces

[Lookup guide](README.md) · [Rules](method.md)

## Greater Faydark

Take a new Wood Elf ranger following Tunare. [Faydarks Champions](profiles/0200.md#faction-246) has base 0. [Selectors](evidence/t-modifiers.tsv) r4, c4 and d215 each add 50. With no other effects the player starts at 150, already Amiable.

The [orc pawn](zones/gfaydark.md) type 54015 belongs to group 32 and primary 234. A credited kill costs 1 Crushbone Orcs and 1 Indigo Brotherhood. It grants 1 each to Faydarks Champions, Storm Guard and Emerald Warriors. [Group 32](evidence/t-relations.tsv) also treats KOS_animal as hostile but awards no points for that relationship.

[Dill Fireshine](../quests/zones/gfaydark/t-gfaydark.md#t01365) is type 54109, group 222, primary 246. His [trade branch](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/gfaydark/Dill_Fireshine.lua#L48-L54) checks at least 100 standing and two Orc Hatchets (12108). Credit the following changes once on success regardless of the random weapon outcome.

| Faction | Kill one pawn | Complete one trade | Kill Dill instead of trading |
|---|---:|---:|---:|
| Faydarks Champions 246 | +1 | +10 | −10 |
| Crushbone Orcs 234 | −1 | −2 | +2 |
| Indigo Brotherhood 270 | −1 | 0 | 0 |
| Storm Guard 312 | +1 | 0 | 0 |
| Emerald Warriors 326 | +1 | 0 | 0 |
| King Tearis Thex 279 | 0 | +2 | −2 |
| Clerics of Tunare 226 | 0 | +2 | −2 |
| Soldiers of Tunare 310 | 0 | +2 | −2 |

With the hatchets already available, one credited pawn kill followed by one successful exchange takes adjusted Champions standing from 150 to 161. Only 11 points are earned. Recomputing race, class or deity modifiers must not add another 150 to saved standing.

## Cases where a shortcut fails

* **Other faction only.** [Edvard Tommels](evidence/t-npc.tsv) type 1134 has primary 5028 Indifferent. His group 917 costs 10 Qeynos Citizens (121) without changing the primary.
* **Changing groups.** [Captain Klunga](evidence/t-switches.tsv) switches to group 79 at waypoint 2. Use the group at death. Imxil Tbrow and Talym Shoontar also illustrate temporary clearing and restoration.
* **Shared armor helper.** [Argash](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/thurgadina/Argash.lua#L33) requires Kindly or better for the successful exchange. The [Thurgadin callback](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lua_modules/velious_quest_helper.lua#L198-L260) grants Coldain 406 +75 and Dain 405 +18, with Kromzek 448 −1 and Kromrif 419 −37. Use the constants local to this callback when reviewing the earlier quest summary.
* **Conflicting ID.** [Barlek Stonefist](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/kael/Barlek_Stonefist.lua#L51) requires Ally or better. The [Kael callback](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/lua_modules/velious_quest_helper.lua#L245-L260) gives Kromzek 448 +75, ID 188 +18, King Tormax 429 +18 and Claws of Veeshan 430 −37. Both TAKP and [Quarm](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/lua_modules/velious_quest_helper.lua#L245-L260) call 188 KROMRIF locally, but the [faction table](evidence/t-factions.tsv) identifies 188 as Yeti and 419 as Kromrif. Keep 188 as observed and flag the intended recipient for historical review.

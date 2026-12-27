# Befallen · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a giant rat](#t00249) · [a greater skeleton](#t00250) · [a plague rat](#t00251) · [a putrid skeleton](#t00252) · [a skeletal excavator](#t00253) · [a skeletal foreman](#t00247) · [Gynok Moltor](#t00248) · [Sir Ariam Arcanum](#t00246) · [skeleton Lrodd](#t00254)

## T00249

**a giant rat** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/befallen/a_giant_rat.lua)

NPC candidates 36020

See the source for control flow or shared behavior.

## T00250

**a greater skeleton** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/befallen/a_greater_skeleton.lua)

NPC candidates 36037

See the source for control flow or shared behavior.

## T00251

**a plague rat** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/befallen/a_plague_rat.lua)

NPC candidates 36022

See the source for control flow or shared behavior.

## T00252

**a putrid skeleton** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/befallen/a_putrid_skeleton.lua)

NPC candidates 36030

See the source for control flow or shared behavior.

## T00253

**a skeletal excavator** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/befallen/a_skeletal_excavator.lua)

NPC candidates 36004

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 3 | chance\_spawn \<= 20 | unique\_spawn #a\_skeletal\_foreman · 36092, 0, 0, -43.5, -339.8, -10.9 |

## T00247

**a skeletal foreman** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/befallen/%23a_skeletal_foreman.lua)

NPC candidates 36092

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | unique\_spawn #Sir\_Ariam\_Arcanum · 36091, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading |

## T00248

**Gynok Moltor** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/befallen/Gynok_Moltor.lua)

NPC candidates 36103

See the source for control flow or shared behavior.

## T00246

**Sir Ariam Arcanum** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/befallen/%23Sir_Ariam_Arcanum.lua)

NPC candidates 36091

**Inputs** · hail / task / truth / dead / who are you \| what are you / travel to felwithe

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| spawn\_event · - | — | set\_timer "depop", 1200000 |
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/befallen/%23Sir_Ariam_Arcanum.lua#L7) \[task\] · Befallen's, destroying, accursed, purposes, masters, minions · gratitude |
| event\_say · 8 | e.message:findi("task") | [L9 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/befallen/%23Sir_Ariam_Arcanum.lua#L9) \[Knights of Truth / The Dead\] · Knights, Truth, Freeport, Queen, Neriak, Dead, addressed, delivered, desperate, parchment, contents · question |
| event\_say · 10 | e.message:findi("truth") | [L11 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/befallen/%23Sir_Ariam_Arcanum.lua#L11) Sir, Artanis, Freeport, Marnek, Burning, Dead, necromancer, delivered, nefarious, entombed, strength · request • SummonCursorItem Ghostly Bridle #31492 • SummonCursorItem Scroll of the Burning Dead #18474 • depop |
| event\_say · 15 | e.message:findi("dead") | [L16 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/befallen/%23Sir_Ariam_Arcanum.lua#L16) Queens, Xon, Queen, Thex's, Marnek, Burning, Dead, necromancer, assistant, interests, nefarious, parchment · request • SummonCursorItem Ghostly Bridle #31492 • SummonCursorItem Scroll of the Burning Dead #18474 • depop |
| event\_say · 20 | e.message:findi("who are you") or e.message:findi("what are you") | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/befallen/%23Sir_Ariam_Arcanum.lua#L21) Sir, Ariam, Arcanum, Tunare, Felwithe, personal, provided, account, paladin, welcome · directions, greeting, question |
| event\_say · 22 | e.message:findi("travel to felwithe") | [L23 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/befallen/%23Sir_Ariam_Arcanum.lua#L23) Something, persisted, survival, deliver, sisters, buried · request, gratitude, standing • SummonCursorItem Arrialla's Expended Token #31493 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · - | — | depop |

## T00254

**skeleton Lrodd** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/befallen/skeleton_Lrodd.lua)

NPC candidates 36064

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | A Tattered Cloth Note #18891 | [L5 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/befallen/skeleton_Lrodd.lua#L5) Search, Windstream, Two, Three, mallet · directions • spawn2 Cmdr\_Windstream · 36096, 0, 0, -88, -637, -66, 127 |
| event\_trade · - | — | return\_items NPC, player, e.trade |


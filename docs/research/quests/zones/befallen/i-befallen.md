# Befallen · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a giant rat](#i00513) · [a greater skeleton](#i00514) · [a plague rat](#i00515) · [a putrid skeleton](#i00516) · [a skeletal excavator](#i00517) · [a skeletal foreman](#i00508) · [Flighty Rose Wisp](#i00509) · [Gynok Moltor](#i00510) · [Sir Ariam Arcanum](#i00507) · [skeleton Lrodd](#i00518) · [Wraps McGee](#i00511) · [Zeek](#i00512)

## I00513

**a giant rat** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/befallen/a_giant_rat.lua)

NPC candidates 36020, 36016, 36012

See the source for control flow or shared behavior.

## I00514

**a greater skeleton** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/befallen/a_greater_skeleton.lua)

NPC candidates 36037, 36036, 36026

See the source for control flow or shared behavior.

## I00515

**a plague rat** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/befallen/a_plague_rat.lua)

NPC candidates 36021, 36072, 36022

See the source for control flow or shared behavior.

## I00516

**a putrid skeleton** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/befallen/a_putrid_skeleton.lua)

NPC candidates 36003, 36041, 36030

See the source for control flow or shared behavior.

## I00517

**a skeletal excavator** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/befallen/a_skeletal_excavator.lua)

NPC candidates 36006, 36004

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 6 | chance\_spawn \<= 20 | unique\_spawn #a\_skeletal\_foreman · 36092, 0, 0, -43.5, -339.8, -10.9, 0 |

## I00508

**a skeletal foreman** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/befallen/%2523a_skeletal_foreman.lua)

NPC candidates 36092

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | [L5 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/befallen/%2523a_skeletal_foreman.lua#L5) Dig, Uncover, Burning, Dead, destroy, masters, recover, faster, forces · request, hunt |
| event\_spawn · - | — | set\_timer "shout", 5 \* 60 \* 1000 |
| event\_timer · 10 | e.timer == "shout" | [L11 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/befallen/%2523a_skeletal_foreman.lua#L11) Dig, Uncover, Burning, Dead, destroy, masters, recover, faster, forces · request, hunt |
| event\_death\_complete · - | — | unique\_spawn #Sir\_Ariam\_Arcanum · 36091, 0, 0, -43.5, -339.8, -10.9, 0 |

## I00509

**Flighty Rose Wisp** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/befallen/Flighty_Rose_Wisp.lua)

NPC candidates 36102

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 10 \* 60 \* 1000 |
| event\_timer · - | — | depop |
| event\_death\_complete · - | — | stop\_timer "depop" |

## I00510

**Gynok Moltor** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/befallen/Gynok_Moltor.lua)

NPC candidates 36103

See the source for control flow or shared behavior.

## I00507

**Sir Ariam Arcanum** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/befallen/%2523Sir_Ariam_Arcanum.lua)

NPC candidates 36091

**Inputs** · hail / task / truth / dead / who are you \| what are you / travel to felwithe

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| spawn\_event · - | — | set\_timer "depop", 20 \* 60 \* 1000 |
| event\_say · 9 | e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/befallen/%2523Sir_Ariam_Arcanum.lua#L10) \[task\] · Befallen's, destroying, accursed, purposes, masters, minions · gratitude |
| event\_say · 11 | e.message:findi("task") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/befallen/%2523Sir_Ariam_Arcanum.lua#L12) \[Knights of Truth / The Dead\] · Knights, Truth, Freeport, Queen, Neriak, Dead, addressed, delivered, desperate, parchment, contents · question |
| event\_say · 13 | e.message:findi("truth") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/befallen/%2523Sir_Ariam_Arcanum.lua#L14) Sir, Artanis, Freeport, Marnek, Burning, Dead, necromancer, delivered, nefarious, entombed, strength · request • SummonItem Ghostly Bridle #31492 • SummonItem Scroll of the Burning Dead #18474 • depop |
| event\_say · 18 | e.message:findi("dead") | [L19 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/befallen/%2523Sir_Ariam_Arcanum.lua#L19) Queens, Xon, Queen, Thex's, Marnek, Burning, Dead, necromancer, assistant, interests, nefarious, parchment · request • SummonItem Ghostly Bridle #31492 • SummonItem Scroll of the Burning Dead #18474 • depop |
| event\_say · 23 | e.message:findi("who are you") or e.message:findi("what are you") | [L24 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/befallen/%2523Sir_Ariam_Arcanum.lua#L24) Sir, Ariam, Arcanum, Tunare, Felwithe, personal, provided, account, paladin, welcome · directions, greeting, question |
| event\_say · 25 | e.message:findi("travel to felwithe") | [L26 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/befallen/%2523Sir_Ariam_Arcanum.lua#L26) Something, persisted, survival, deliver, sisters, buried · request, gratitude, standing • SummonItem Arrialla's Expended Token #31493 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · - | — | depop |

## I00518

**skeleton Lrodd** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/befallen/skeleton_Lrodd.lua)

NPC candidates 36040, 36064

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 3 | Tattered Cloth Note #18891 | [L4 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/befallen/skeleton_Lrodd.lua#L4) Search, Windstream, Two, Three, mallet · directions • spawn2 Cmdr\_Windstream · 36096, 0, 0, -88, -637, -66, 254 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I00511

**Wraps McGee** · say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/befallen/Wraps_McGee.lua)

NPC candidates 36098

**Inputs** · trick or treat

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "shout", 10 \* 60 \* 1000 |
| event\_say · 7 | e.message:findi("trick or treat") | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/befallen/Wraps_McGee.lua#L8) Hahaha, i'll, wrap · question • SummonItem pool ? #84091 \| ? #84092 \| ? #84093 \| Tasty Candy #6800 \| Tasty Candy #6800 \| Tasty Candy #6800 \| Tasty Candy #6800 \| Tasty Candy #6800 \| Tasty Candy #6800 \| Tasty Candy #6800 • update\_task\_activity 500220, 9, 1 |
| event\_timer · 15 | e.timer == "shout" | [L16 Shout](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/befallen/Wraps_McGee.lua#L16) Trick, Smell, treat, feet · request |

## I00512

**Zeek** · say, dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/befallen/Zeek.lua)

NPC candidates 36055

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/befallen/Zeek.lua#L5) destroy, little, dead · hunt, question |


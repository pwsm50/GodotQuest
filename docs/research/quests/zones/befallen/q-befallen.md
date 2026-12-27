# Befallen · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a giant rat](#q00369) · [a greater skeleton](#q00370) · [a plague rat](#q00371) · [a putrid skeleton](#q00372) · [a skeletal excavator](#q00373) · [a skeletal foreman](#q00367) · [Gynok Moltor](#q00368) · [Sir Ariam Arcanum](#q00366) · [skeleton Lrodd](#q00374)

## Q00369

**a giant rat** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/befallen/a_giant_rat.lua)

NPC candidates 36020

Source text matches [T00249](../../zones/befallen/t-befallen.md#t00249). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00370

**a greater skeleton** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/befallen/a_greater_skeleton.lua)

NPC candidates 36037

Source text matches [T00250](../../zones/befallen/t-befallen.md#t00250). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00371

**a plague rat** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/befallen/a_plague_rat.lua)

NPC candidates 36022

Source text matches [T00251](../../zones/befallen/t-befallen.md#t00251). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00372

**a putrid skeleton** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/befallen/a_putrid_skeleton.lua)

NPC candidates 36030

Source text matches [T00252](../../zones/befallen/t-befallen.md#t00252). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00373

**a skeletal excavator** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/befallen/a_skeletal_excavator.lua)

NPC candidates 36004

Source text matches [T00253](../../zones/befallen/t-befallen.md#t00253). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00367

**a skeletal foreman** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/befallen/%23a_skeletal_foreman.lua)

NPC candidates 36092

Source text matches [T00247](../../zones/befallen/t-befallen.md#t00247). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00368

**Gynok Moltor** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/befallen/Gynok_Moltor.lua)

NPC candidates 36103

Source text matches [T00248](../../zones/befallen/t-befallen.md#t00248). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00366

**Sir Ariam Arcanum** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/befallen/%23Sir_Ariam_Arcanum.lua)

NPC candidates 36091

**Inputs** · hail / task / truth / dead / who are you \| what are you / travel to felwithe

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1200000 |
| event\_say · 6 | e.message:findi("hail") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/befallen/%23Sir_Ariam_Arcanum.lua#L7) \[task\] · Befallen's, destroying, accursed, purposes, masters, minions · gratitude |
| event\_say · 8 | e.message:findi("task") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/befallen/%23Sir_Ariam_Arcanum.lua#L9) \[Knights of Truth / The Dead\] · Knights, Truth, Freeport, Queen, Neriak, Dead, addressed, delivered, desperate, parchment, contents · question |
| event\_say · 10 | e.message:findi("truth") | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/befallen/%23Sir_Ariam_Arcanum.lua#L11) Sir, Artanis, Freeport, Marnek, Burning, Dead, necromancer, delivered, nefarious, entombed, strength · request • SummonCursorItem Ghostly Bridle #31492 • SummonCursorItem Scroll of the Burning Dead #18474 • depop |
| event\_say · 15 | e.message:findi("dead") | [L16 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/befallen/%23Sir_Ariam_Arcanum.lua#L16) Queens, Xon, Queen, Thex's, Marnek, Burning, Dead, necromancer, assistant, interests, nefarious, parchment · request • SummonCursorItem Ghostly Bridle #31492 • SummonCursorItem Scroll of the Burning Dead #18474 • depop |
| event\_say · 20 | e.message:findi("who are you") or e.message:findi("what are you") | [L21 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/befallen/%23Sir_Ariam_Arcanum.lua#L21) Sir, Ariam, Arcanum, Tunare, Felwithe, personal, provided, account, paladin, welcome · directions, greeting, question |
| event\_say · 22 | e.message:findi("travel to felwithe") | [L23 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/befallen/%23Sir_Ariam_Arcanum.lua#L23) Something, persisted, survival, deliver, sisters, buried · request, gratitude, standing • SummonCursorItem Arriallas Expended Token #31493 |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_timer · - | — | depop |

## Q00374

**skeleton Lrodd** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/befallen/skeleton_Lrodd.lua)

NPC candidates 36064

Source text matches [T00254](../../zones/befallen/t-befallen.md#t00254). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.


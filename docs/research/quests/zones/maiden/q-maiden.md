# The Maiden's Eye · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a mind burrower](#q02591) · [a reanimated drudge](#q02592) · [A skeletal drudge](#q02589) · [a vampyre bat](#q02588) · [A vampyre bat](#q02590) · [Agent of Druzzil](#q02593) · [The ground](#q02594)

## Q02591

**a mind burrower** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/maiden/%23a_mind_burrower.lua)

NPC candidates 173002

Source text matches [T02362](../../zones/maiden/t-maiden.md#t02362). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02592

**a reanimated drudge** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/maiden/%23a_reanimated_drudge.lua)

NPC candidates 173106

Source text matches [T02363](../../zones/maiden/t-maiden.md#t02363). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02589

**A skeletal drudge** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/maiden/%23A_skeletal_drudge.lua)

NPC candidates 173359

Source text matches [T02360](../../zones/maiden/t-maiden.md#t02360). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02588

**a vampyre bat** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/maiden/%23%23a_vampyre_bat.lua)

NPC candidates 173033, 173366

Source text matches [T02359](../../zones/maiden/t-maiden.md#t02359). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02590

**A vampyre bat** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/maiden/%23A_vampyre_bat.lua)

NPC candidates 173033

Source text matches [T02361](../../zones/maiden/t-maiden.md#t02361). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02593

**Agent of Druzzil** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/maiden/Agent_of_Druzzil.lua)

NPC candidates 1200021

**Inputs** · Hail / Lute

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("Hail") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/maiden/Agent_of_Druzzil.lua#L5) \[Lute\] · Akheva, Ruins, Doomshade, Dawnshroud, Peaks, Lute, distribution, preventing, encounter, specific, temporal · directions, greeting, question · variable |
| event\_say · 6 | e.message:findi("Lute") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/maiden/Agent_of_Druzzil.lua#L7) lute', phat · directions • CastSpell 982, player.ID, 0, 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q02594

**The ground** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/maiden/The_ground.lua)

NPC candidates 173034

Source text matches [T02364](../../zones/maiden/t-maiden.md#t02364). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.


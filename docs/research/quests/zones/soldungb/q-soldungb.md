# Nagafen's Lair · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Lord Nagafen](#q04817) · [Targin the Rock](#q04818) · [Zordak Ragefire](#q04815) · [Zordak Ragefire](#q04816) · [Zordak Ragefire](#q04819)

## Q04817

**Lord Nagafen** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/soldungb/Lord_Nagafen.lua)

NPC candidates 32040

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 14 | e.joined | set\_timer "1", 1000 |
| event\_combat · 16 | otherwise | stop\_timer "1" |
| event\_signal · 31 | e.signal == 1 | [L32 Shout](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/soldungb/Lord_Nagafen.lua#L32) Ring, Claws, Sleeper, Lady, Vox, awakened, glorious, nuptials, delayed, proceed |

## Q04818

**Targin the Rock** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/soldungb/Targin_the_Rock.lua)

NPC candidates 32067

**Inputs** · Hail

Source text matches [T04572](../../zones/soldungb/t-soldungb.md#t04572). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04815

**Zordak Ragefire** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/soldungb/%23%23Zordak_Ragefire.lua)

NPC candidates 32038, 32003

Source text matches [T04568](../../zones/soldungb/t-soldungb.md#t04568). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04816

**Zordak Ragefire** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/soldungb/%23Zordak_Ragefire.lua)

NPC candidates 32003

**Inputs** · hail

Source text matches [T04569](../../zones/soldungb/t-soldungb.md#t04569). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04819

**Zordak Ragefire** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/soldungb/Zordak_Ragefire.lua)

NPC candidates 32038

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/soldungb/Zordak_Ragefire.lua#L3) Zordak's, Plasmatic, Priesthood, Lord, Nagafen's, unblinking, creature, fortress, powerful, untimely · greeting, conflict |
| event\_trade · 10 | Shimmering Pearl #28054 | [L11 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/soldungb/Zordak_Ragefire.lua#L11) Triumvirate, Skyfire, Missionaries, expression, shimmering, succeeded, engulfed, homeland · request, hunt • QuestReward Swirling Pearl #28059 + Zordak's Box of Bindings #17175 |
| event\_trade · - | — | return\_items NPC, player, e.trade |


# soldungb\_tryout · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Lord Nagafen](#q04820) · [Targin the Rock](#q04821) · [Zordak Ragefire](#q04822)

## Q04820

**Lord Nagafen** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/soldungb_tryout/Lord_Nagafen.lua)

NPC candidates 32340

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 14 | e.joined | set\_timer "1", 1000 |
| event\_combat · 16 | otherwise | stop\_timer "1" |
| event\_signal · 31 | e.signal == 1 | [L32 Shout](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/soldungb_tryout/Lord_Nagafen.lua#L32) Ring, Claws, Sleeper, Lady, Vox, awakened, glorious, nuptials, delayed, proceed |

## Q04821

**Targin the Rock** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/soldungb_tryout/Targin_the_Rock.lua)

NPC candidates 32367

**Inputs** · Hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("Hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/soldungb_tryout/Targin_the_Rock.lua#L3) personal, actions, affront, history, learn |
| event\_attack · - | — | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/soldungb_tryout/Targin_the_Rock.lua#L8) personal, actions, affront, history, learn |

## Q04822

**Zordak Ragefire** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/soldungb_tryout/Zordak_Ragefire.lua)

NPC candidates 91005, 32338

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/soldungb_tryout/Zordak_Ragefire.lua#L3) Zordak's, Plasmatic, Priesthood, Lord, Nagafen's, unblinking, creature, fortress, powerful, untimely · greeting, conflict |
| event\_trade · 10 | Shimmering Pearl #28054 | [L11 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/soldungb_tryout/Zordak_Ragefire.lua#L11) Triumvirate, Skyfire, Missionaries, expression, shimmering, succeeded, engulfed, homeland · request, hunt • QuestReward Swirling Pearl #28059 + Zordak's Box of Bindings #17175 |
| event\_trade · - | — | return\_items NPC, player, e.trade |


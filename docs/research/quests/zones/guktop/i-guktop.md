# Guk · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a froglok gaz knight](#i02655) · [a froglok gaz shaman](#i02656) · [a froglok gaz squire](#i02657) · [a froglok gaz warrior](#i02658) · [a froglok ton warrior](#i02659) · [a saltwater croc](#i02660) · [an ancient croc](#i02661) · [an old froglok](#i02662) · [croc trigger](#i02663)

## I02655

**a froglok gaz knight** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guktop/a_froglok_gaz_knight.lua)

NPC candidates 65039, 65016, 65007

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_killed\_merit · 4>5>8 | player:IsTaskActive(5786) → math.random(100) \<= 30 → otherwise | [L9 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guktop/a_froglok_gaz_knight.lua#L9) impression, pattern, perfect, search, bags · directions |

## I02656

**a froglok gaz shaman** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guktop/a_froglok_gaz_shaman.lua)

NPC candidates 65081, 65014, 65044

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_killed\_merit · 4>5>8 | player:IsTaskActive(5786) → math.random(100) \<= 30 → otherwise | [L9 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guktop/a_froglok_gaz_shaman.lua#L9) impression, pattern, perfect, search, bags · directions |

## I02657

**a froglok gaz squire** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guktop/a_froglok_gaz_squire.lua)

NPC candidates 65140

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_killed\_merit · 4>5>8 | player:IsTaskActive(5786) → math.random(100) \<= 30 → otherwise | [L9 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guktop/a_froglok_gaz_squire.lua#L9) impression, pattern, perfect, search, bags · directions |

## I02658

**a froglok gaz warrior** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guktop/a_froglok_gaz_warrior.lua)

NPC candidates 65040, 65042, 65043

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_killed\_merit · 4>5>8 | player:IsTaskActive(5786) → math.random(100) \<= 30 → otherwise | [L9 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guktop/a_froglok_gaz_warrior.lua#L9) impression, pattern, perfect, search, bags · directions |

## I02659

**a froglok ton warrior** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guktop/a_froglok_ton_warrior.lua)

NPC candidates 65010, 65011, 65013, 65033, 65008

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_killed\_merit · 4>5>8 | player:IsTaskActive(5785) → math.random(100) \<= 20 → otherwise | [L9 Message](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guktop/a_froglok_ton_warrior.lua#L9) impression, pattern, perfect, search, bags · directions |

## I02660

**a saltwater croc** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guktop/a_saltwater_croc.lua)

NPC candidates 65134, 65068, 65069, 65095, 65094

Source text matches [T01551](../../zones/guktop/t-guktop.md#t01551). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I02661

**an ancient croc** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guktop/an_ancient_croc.lua)

NPC candidates 65139

Source text matches [T01552](../../zones/guktop/t-guktop.md#t01552). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## I02662

**an old froglok** · trade, say, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guktop/an_old_froglok.lua)

NPC candidates 65089

**Inputs** · hail / mask / help

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 8>9 | fac \< 3 → e.message:findi("hail") | [L10 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guktop/an_old_froglok.lua#L10) Frroooaaaaaakkkk |
| event\_say · 8>11 | fac \< 3 → e.message:findi("mask") | [L12 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guktop/an_old_froglok.lua#L12) Frroooaaaaaakkkk, Speciaaal, Lost, Baaad, Maaagic, aaalmost, maaake, maaask, sneaky, taaake |
| event\_say · 8>13 | fac \< 3 → e.message:findi("help") | [L14 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guktop/an_old_froglok.lua#L14) Frroooaaaaaakkkk, froglock, mastodon, supplies, cloaaak, essence · request |
| event\_trade · 23>24 | fac \< 3 → Picturebook #11275 | [L25 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guktop/an_old_froglok.lua#L25) Frroooaaaaaakkkk, Owww, Maaaybe, picture, maaask, recipe, taaake, bones • SummonItem Elf Essence Recipe #18499 • Faction Frogloks of Guk #251 10 • AddEXP 500 |
| event\_trade · 23>30 | fac \< 3 → Elf Essence #11274 + Reet Froglok Crown #11276 + Vial of Purified Mana #10254 + Velium Mastodon Fur Cloak #26999 | [L31 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guktop/an_old_froglok.lua#L31) Frroooaaaaaakkkk, Maaagic, Taaake, uttering, cloaaak, froglok, froaks, waaarm · standing • SummonItem Crown of Deceit #11277 • Faction Frogloks of Guk #251 10 • AddEXP 500 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I02663

**croc trigger** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/guktop/croc_trigger.lua)

NPC candidates 65150

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | croc\_spawns croc\_spawns |
| croc\_spawns · 12 | RandomNumber \<=45 | spawn2 RandomCroc, 0, 0, 470, 1661, -70, 132 • spawn2 RandomCroc, 0, 0, 462, 1653, -70, 132 |
| croc\_spawns · 16 | RandomNumber \> 45 and RandomNumber \<= 75 | spawn2 RandomCroc, 0, 0, 470, 1661, -70, 132 • spawn2 RandomCroc, 0, 0, 462, 1653, -70, 132 • spawn2 RandomCroc, 0, 0, 450, 1661, -70, 132 |
| croc\_spawns · 21 | RandomNumber \> 75 and RandomNumber \<= 90 | spawn2 RandomCroc, 0, 0, 470, 1661, -70, 132 |
| croc\_spawns · 24 | RandomNumber \> 90 and RandomNumber \<= 95 | spawn2 an\_ancient\_croc · 65139, 0, 0, 462, 1653, -70, 132 |
| croc\_spawns · 27 | RandomNumber \> 95 and RandomNumber \<= 98 | spawn2 RandomCroc, 0, 0, 470, 1661, -70, 132 • spawn2 RandomCroc, 0, 0, 462, 1653, -70, 132 • spawn2 RandomCroc, 0, 0, 450, 1661, -70, 132 • spawn2 RandomCroc, 0, 0, 459, 1671, -70, 132 |
| croc\_spawns · 33 | RandomNumber \> 98 | spawn2 RandomCroc, 0, 0, 470, 1661, -70, 132 • spawn2 RandomCroc, 0, 0, 462, 1653, -70, 132 • spawn2 RandomCroc, 0, 0, 450, 1661, -70, 132 • spawn2 RandomCroc, 0, 0, 459, 1671, -70, 132 • spawn2 RandomCroc, 0, 0, 480, 1667, -70, 132 |
| event\_signal · 45 | CrocUp == 0 | set\_timer "spawn timer", 990000 |
| event\_timer · 51 | e.timer == "spawn timer" | croc\_spawns croc\_spawns • stop\_timer "spawn timer" |


# Guk · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a saltwater croc](#t01551) · [an ancient croc](#t01552) · [an old froglok](#t01553) · [croc trigger](#t01554)

## T01551

**a saltwater croc** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/guktop/a_saltwater_croc.lua)

NPC candidates 65134

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal croc\_trigger · 65150, 1 |

## T01552

**an ancient croc** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/guktop/an_ancient_croc.lua)

NPC candidates 65139

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · - | — | signal croc\_trigger · 65150, 1 |

## T01553

**an old froglok** · trade, say, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/guktop/an_old_froglok.lua)

NPC candidates 65002

**Inputs** · hail / mask / help

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | player:GetFaction(NPC) \< 3 → e.message:findi("hail") | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/guktop/an_old_froglok.lua#L4) Frroooaaaaaakkkk |
| event\_say · 2>5 | player:GetFaction(NPC) \< 3 → e.message:findi("mask") | [L6 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/guktop/an_old_froglok.lua#L6) Frroooaaaaaakkkk, Speciaaal, Lost, Baaad, Maaagic, aaalmost, maaake, maaask, sneaky, taaake |
| event\_say · 2>7 | player:GetFaction(NPC) \< 3 → e.message:findi("help") | [L8 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/guktop/an_old_froglok.lua#L8) Frroooaaaaaakkkk, froglock, mastodon, supplies, cloaaak, essence · request |
| event\_trade · 16 | player:GetFaction(NPC) \< 3 and Picturebook #11275 | [L17 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/guktop/an_old_froglok.lua#L17) Frroooaaaaaakkkk, Owww, Maaaybe, picture, maaask, recipe, taaake, bones • Faction Frogloks of Guk #251 1 • QuestReward Elf Essence Recipe #18499 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · 20 | player:GetFaction(NPC) \< 3 and Elf Essence #11274 + Reet Froglok Crown #11276 + Vial of Purified Mana #10254 + Velium Mastodon Fur Cloak #26999 | [L21 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/guktop/an_old_froglok.lua#L21) Frroooaaaaaakkkk, Maaagic, Taaake, uttering, cloaaak, froglok, froaks, waaarm · standing • Faction Frogloks of Guk #251 10 • QuestReward Crown of Deceit #11277 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## T01554

**croc trigger** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/guktop/croc_trigger.lua)

NPC candidates 65150

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | croc\_spawns croc\_spawns |
| croc\_spawns · 12 | RandomNumber \<=45 | spawn2 a\_saltwater\_croc · RandomCroc, 0, 0, 470, 1661, -70, 66 • spawn2 a\_saltwater\_croc · RandomCroc, 0, 0, 462, 1653, -70, 66 |
| croc\_spawns · 16 | RandomNumber \> 45 and RandomNumber \<= 73 | spawn2 a\_saltwater\_croc · RandomCroc, 0, 0, 470, 1661, -70, 66 • spawn2 a\_saltwater\_croc · RandomCroc, 0, 0, 462, 1653, -70, 66 • spawn2 a\_saltwater\_croc · RandomCroc, 0, 0, 450, 1661, -70, 66 |
| croc\_spawns · 21 | RandomNumber \> 73 and RandomNumber \<= 85 | spawn2 a\_saltwater\_croc · RandomCroc, 0, 0, 470, 1661, -70, 66 |
| croc\_spawns · 24 | RandomNumber \> 85 and RandomNumber \<= 95 | spawn2 an\_ancient\_croc · 65139, 0, 0, 462, 1653, -70, 66 |
| croc\_spawns · 27 | RandomNumber \> 95 and RandomNumber \<= 98 | spawn2 a\_saltwater\_croc · RandomCroc, 0, 0, 470, 1661, -70, 66 • spawn2 a\_saltwater\_croc · RandomCroc, 0, 0, 462, 1653, -70, 66 • spawn2 a\_saltwater\_croc · RandomCroc, 0, 0, 450, 1661, -70, 66 • spawn2 a\_saltwater\_croc · RandomCroc, 0, 0, 459, 1671, -70, 66 |
| croc\_spawns · 33 | RandomNumber \> 98 | spawn2 a\_saltwater\_croc · RandomCroc, 0, 0, 470, 1661, -70, 66 • spawn2 a\_saltwater\_croc · RandomCroc, 0, 0, 462, 1653, -70, 66 • spawn2 a\_saltwater\_croc · RandomCroc, 0, 0, 450, 1661, -70, 66 • spawn2 a\_saltwater\_croc · RandomCroc, 0, 0, 459, 1671, -70, 66 • spawn2 a\_saltwater\_croc · RandomCroc, 0, 0, 480, 1667, -70, 66 |
| event\_signal · 45 | CrocUp == 0 | set\_timer "spawn timer", 975000 |
| event\_timer · 51 | e.timer == "spawn timer" | croc\_spawns croc\_spawns • stop\_timer "spawn timer" |


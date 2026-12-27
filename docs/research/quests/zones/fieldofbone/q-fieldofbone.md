# Field of Bone · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a lesser spirit](#q01188) · [an Iksar manslayer](#q01189) · [Crusader Quarg](#q01175) · [Gharg Oberbord](#q01176) · [Oracle Qulin](#q01177) · [Oracle Vauris](#q01178) · [Pendle Dashinger](#q01179) · [Soulbinder Shakar](#q01180) · [Trooper Chikzik](#q01181) · [Trooper Grouko](#q01182) · [Trooper Gummin](#q01183) · [Trooper Harpin](#q01184) · [Trooper Mozo](#q01185) · [Trooper Taer](#q01186) · [Warlord Zyzz](#q01187)

## Q01188

**a lesser spirit** · say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fieldofbone/a_lesser_spirit.lua)

NPC candidates 68251, 69149, 50306, 78211

**Inputs** · hail / yes / threatened my life / what are you \| who are you / know more

Source text matches [T01002](../../zones/fieldofbone/t-fieldofbone.md#t01002). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01189

**an Iksar manslayer** · trade, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fieldofbone/an_Iksar_manslayer.lua)

NPC candidates 78066

Source text matches [T01003](../../zones/fieldofbone/t-fieldofbone.md#t01003). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01175

**Crusader Quarg** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fieldofbone/Crusader_Quarg.lua)

NPC candidates 78072

**Inputs** · hail / collect.\* rok nilok

Source text matches [T00990](../../zones/fieldofbone/t-fieldofbone.md#t00990). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01176

**Gharg Oberbord** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fieldofbone/Gharg_Oberbord.lua)

NPC candidates 78090

Source text matches [T00991](../../zones/fieldofbone/t-fieldofbone.md#t00991). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01177

**Oracle Qulin** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fieldofbone/Oracle_Qulin.lua)

NPC candidates 78064

Source text matches [T00992](../../zones/fieldofbone/t-fieldofbone.md#t00992). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01178

**Oracle Vauris** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fieldofbone/Oracle_Vauris.lua)

NPC candidates 78082

**Inputs** · hail / rile / xalgoz / other / venril / emperor

Source text matches [T00993](../../zones/fieldofbone/t-fieldofbone.md#t00993). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01179

**Pendle Dashinger** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fieldofbone/Pendle_Dashinger.lua)

NPC candidates 78102

**Inputs** · hail / kaesora

Source text matches [T00994](../../zones/fieldofbone/t-fieldofbone.md#t00994). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01180

**Soulbinder Shakar** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fieldofbone/Soulbinder_Shakar.lua)

NPC candidates 1501016

**Inputs** · Hail / bind my soul

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("Hail") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fieldofbone/Soulbinder_Shakar.lua#L5) \[bind your soul\] · Order, Eternity, reincarnated, location, returns, member, bound · greeting · variable |
| event\_say · 6 | e.message:findi("bind my soul") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fieldofbone/Soulbinder_Shakar.lua#L7) Binding, return, soul · request, conflict • CastSpell 2049, player.ID, 0, 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01181

**Trooper Chikzik** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fieldofbone/Trooper_Chikzik.lua)

NPC candidates 78073

**Inputs** · hail

Source text matches [T00995](../../zones/fieldofbone/t-fieldofbone.md#t00995). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01182

**Trooper Grouko** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fieldofbone/Trooper_Grouko.lua)

NPC candidates 78075

**Inputs** · hail

Source text matches [T00996](../../zones/fieldofbone/t-fieldofbone.md#t00996). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01183

**Trooper Gummin** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fieldofbone/Trooper_Gummin.lua)

NPC candidates 78069

**Inputs** · hail / sign the restraining order

Source text matches [T00997](../../zones/fieldofbone/t-fieldofbone.md#t00997). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01184

**Trooper Harpin** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fieldofbone/Trooper_Harpin.lua)

NPC candidates 78074

**Inputs** · hail

Source text matches [T00998](../../zones/fieldofbone/t-fieldofbone.md#t00998). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01185

**Trooper Mozo** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fieldofbone/Trooper_Mozo.lua)

NPC candidates 78076

**Inputs** · hail / kill the decaying skeletons

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fieldofbone/Trooper_Mozo.lua#L3) smugly • [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fieldofbone/Trooper_Mozo.lua#L4) \[kill the decaying skeletons\] · Bah, Wetting, adventurer, skeletons, decaying, across, pant's · hunt, question |
| event\_say · 5 | e.message:findi("kill the decaying skeletons") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fieldofbone/Trooper_Mozo.lua#L6) Ten, Velious, Hah, skeletons, collect, silvers, trouble, bounce · request, hunt, question |
| event\_trade · - | — | [L12 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fieldofbone/Trooper_Mozo.lua#L12) chips, bone, four |
| event\_trade · 15 | bone\_chips \> 0 | [L17 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fieldofbone/Trooper_Mozo.lua#L17) astonishment, gasp's • [L18 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fieldofbone/Trooper_Mozo.lua#L18) Wha, Fat, impersonating, achievement, froglok, piece's, thought · request, trade, question • Faction Legion of Cabilis #441 1 • Faction Cabilis Residents #440 1 • Faction Scaled Mystics #445 1 • Faction Crusaders of Greenmist #442 1 • Faction Swift Tails #444 1 • QuestReward none · XP 250 · coin 0c math.random(10)s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01186

**Trooper Taer** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fieldofbone/Trooper_Taer.lua)

NPC candidates 78020

**Inputs** · hail / sign the restraining order

Source text matches [T01000](../../zones/fieldofbone/t-fieldofbone.md#t01000). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q01187

**Warlord Zyzz** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/fieldofbone/Warlord_Zyzz.lua)

NPC candidates 78077

**Inputs** · hail / tiny invaders

Source text matches [T01001](../../zones/fieldofbone/t-fieldofbone.md#t01001). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.


# Swamp of No Hope · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Captain Nedar](#q05354) · [Dugroz](#q05355) · [Footman Moglok](#q05356) · [Grik the Exile](#q05357) · [Herikol the Lurker](#q05358) · [Mystic Dovan](#q05359) · [NameCycle](#q05371) · [Scout Eyru](#q05352) · [Scout Eyru](#q05360) · [script init](#q05372) · [Soulbinder Shakar](#q05361) · [Ssessthrass](#q05362) · [The Spirit of Sorrow](#q05353) · [Trooper Fodcod](#q05363) · [Trooper Harkee](#q05364) · [Trooper Inkin](#q05365) · [Trooper Keat](#q05366) · [Trooper Lorgen](#q05367) · [Trooper Nilzik](#q05368) · [Ulump Pujluk](#q05369) · [Warlord Hikyg](#q05370)

## Q05354

**Captain Nedar** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/swampofnohope/Captain_Nedar.lua)

NPC candidates 83034

**Inputs** · hail

Source text matches [T05104](../../zones/swampofnohope/t-swampofnohope.md#t05104). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05355

**Dugroz** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/swampofnohope/Dugroz.lua)

NPC candidates 83149

**Inputs** · hail / work / escape / small favor

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/swampofnohope/Dugroz.lua#L5) \[work for them\] · Fffrroaaak, another, anymore, slave, work · directions, standing |
| event\_say · 6 | e.message:findi("work") | [L7 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/swampofnohope/Dugroz.lua#L7) \[escape\] · Finally, Iksar, Dugroz, Hearing, considering, necromancer, frightened, privileges, component |
| event\_say · 8 | e.message:findi("escape") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/swampofnohope/Dugroz.lua#L9) \[small favor\] · discarded, escaped, depths, gladly, myself · request |
| event\_say · 10 | e.message:findi("small favor") | [L11 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/swampofnohope/Dugroz.lua#L11) Dugroz, Kaesora, Lake, Ill, Omen, researching, components, vampire's, chokidai, complete · conflict |
| event\_trade · 17 | Xalgozian Fang #7236 + Jade Chokidai Prod #7256 | [L18 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/swampofnohope/Dugroz.lua#L18) master's, necklace, key--i, thanks, opens · request, directions, gratitude · variable • QuestReward Key to Charasis #20600 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q05356

**Footman Moglok** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/swampofnohope/Footman_Moglok.lua)

NPC candidates 83172

**Inputs** · hail

Source text matches [T05106](../../zones/swampofnohope/t-swampofnohope.md#t05106). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05357

**Grik the Exile** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/swampofnohope/Grik_the_Exile.lua)

NPC candidates 83221

**Inputs** · hail / mission / mercenaries / draw him out / implant / find her

Source text matches [T05107](../../zones/swampofnohope/t-swampofnohope.md#t05107). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05358

**Herikol the Lurker** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/swampofnohope/Herikol_the_Lurker.lua)

NPC candidates 83056

Source text matches [T05108](../../zones/swampofnohope/t-swampofnohope.md#t05108). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05359

**Mystic Dovan** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/swampofnohope/Mystic_Dovan.lua)

NPC candidates 83036

**Inputs** · Hail / cure disease / heal / purge toxins / rok nilok / galdon vok nir?

Source text matches [T05109](../../zones/swampofnohope/t-swampofnohope.md#t05109). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05371

**NameCycle** · encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/swampofnohope/encounters/NameCycle.lua)

Source text matches [T05120](../../zones/swampofnohope/t-swampofnohope.md#t05120). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05352

**Scout Eyru** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/swampofnohope/%23Scout_Eyru.lua)

NPC candidates 83037

Source text matches [T05102](../../zones/swampofnohope/t-swampofnohope.md#t05102). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05360

**Scout Eyru** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/swampofnohope/Scout_Eyru.lua)

NPC candidates 83037

**Inputs** · hail

Source text matches [T05110](../../zones/swampofnohope/t-swampofnohope.md#t05110). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05372

**script init** · shared · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/swampofnohope/script_init.lua)

Source text matches [T05121](../../zones/swampofnohope/t-swampofnohope.md#t05121). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05361

**Soulbinder Shakar** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/swampofnohope/Soulbinder_Shakar.lua)

NPC candidates 1501016

**Inputs** · Hail / bind my soul

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("Hail") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/swampofnohope/Soulbinder_Shakar.lua#L5) \[bind your soul\] · Order, Eternity, reincarnated, location, returns, member, bound · greeting · variable |
| event\_say · 6 | e.message:findi("bind my soul") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/swampofnohope/Soulbinder_Shakar.lua#L7) Binding, return, soul · request, conflict • CastSpell 2049, player.ID, 0, 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q05362

**Ssessthrass** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/swampofnohope/Ssessthrass.lua)

NPC candidates 83074

**Inputs** · hail

Source text matches [T05111](../../zones/swampofnohope/t-swampofnohope.md#t05111). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05353

**The Spirit of Sorrow** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/swampofnohope/%23The_Spirit_of_Sorrow.lua)

NPC candidates 83244

Source text matches [T05103](../../zones/swampofnohope/t-swampofnohope.md#t05103). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05363

**Trooper Fodcod** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/swampofnohope/Trooper_Fodcod.lua)

NPC candidates 83061

**Inputs** · Hail

Source text matches [T05112](../../zones/swampofnohope/t-swampofnohope.md#t05112). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05364

**Trooper Harkee** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/swampofnohope/Trooper_Harkee.lua)

NPC candidates 83065

**Inputs** · Hail

Source text matches [T05113](../../zones/swampofnohope/t-swampofnohope.md#t05113). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05365

**Trooper Inkin** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/swampofnohope/Trooper_Inkin.lua)

NPC candidates 83063

**Inputs** · hail / sign the restraining order

Source text matches [T05114](../../zones/swampofnohope/t-swampofnohope.md#t05114). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05366

**Trooper Keat** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/swampofnohope/Trooper_Keat.lua)

NPC candidates 83064

**Inputs** · hail

Source text matches [T05115](../../zones/swampofnohope/t-swampofnohope.md#t05115). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05367

**Trooper Lorgen** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/swampofnohope/Trooper_Lorgen.lua)

NPC candidates 83066

**Inputs** · Hail

Source text matches [T05116](../../zones/swampofnohope/t-swampofnohope.md#t05116). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05368

**Trooper Nilzik** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/swampofnohope/Trooper_Nilzik.lua)

NPC candidates 83062

**Inputs** · hail

Source text matches [T05117](../../zones/swampofnohope/t-swampofnohope.md#t05117). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05369

**Ulump Pujluk** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/swampofnohope/Ulump_Pujluk.lua)

NPC candidates 83030

**Inputs** · hail / pain / corruption

Source text matches [T05118](../../zones/swampofnohope/t-swampofnohope.md#t05118). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05370

**Warlord Hikyg** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/swampofnohope/Warlord_Hikyg.lua)

NPC candidates 83067

**Inputs** · hail / trooper reporting for duty / geozite

Source text matches [T05119](../../zones/swampofnohope/t-swampofnohope.md#t05119). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.


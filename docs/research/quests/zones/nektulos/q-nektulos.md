# Nektulos Forest · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[BridgeGuards](#q02691) · [Hetha V-Syph](#q02684) · [Kirak Vil](#q02685) · [Leatherfoot Deputy](#q02686) · [orc runner](#q02692) · [script init](#q02693) · [Slarin K-Vekn](#q02687) · [Travis Two Tone](#q02688) · [Venenzi Oberzendi](#q02689) · [Vol T-Vke](#q02690)

## Q02691

**BridgeGuards** · encounter · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/nektulos/encounters/BridgeGuards.lua)

Source text matches [T02460](../../zones/nektulos/t-nektulos.md#t02460). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02684

**Hetha V-Syph** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/nektulos/Hetha_V-Syph.lua)

NPC candidates 25112

**Inputs** · hail

Source text matches [T02453](../../zones/nektulos/t-nektulos.md#t02453). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02685

**Kirak Vil** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/nektulos/Kirak_Vil.lua)

NPC candidates 25301

**Inputs** · hail / hypocrite / paladin

Source text matches [T02454](../../zones/nektulos/t-nektulos.md#t02454). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02686

**Leatherfoot Deputy** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/nektulos/Leatherfoot_Deputy.lua)

NPC candidates 25012, 25013, 25014

**Inputs** · hail

Source text matches [T02455](../../zones/nektulos/t-nektulos.md#t02455). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02692

**orc runner** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/nektulos/orc_runner.lua)

NPC candidates 25025

Source text matches [T02461](../../zones/nektulos/t-nektulos.md#t02461). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02693

**script init** · shared · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/nektulos/script_init.lua)

Source text matches [T02462](../../zones/nektulos/t-nektulos.md#t02462). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02687

**Slarin K-Vekn** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/nektulos/Slarin_K-Vekn.lua)

NPC candidates 25101

**Inputs** · hail / ultricle / dead

Source text matches [T02456](../../zones/nektulos/t-nektulos.md#t02456). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02688

**Travis Two Tone** · say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/nektulos/Travis_Two_Tone.lua)

NPC candidates 25063

**Inputs** · hail / mail \| deliver \| Freeport / interested / deliver \| Freeport

Source text matches [T02457](../../zones/nektulos/t-nektulos.md#t02457). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q02689

**Venenzi Oberzendi** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/nektulos/Venenzi_Oberzendi.lua)

NPC candidates 25113

**Inputs** · hail / master / reagents / task / dark art

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("hail") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/nektulos/Venenzi_Oberzendi.lua#L5) \[master\] · Can't, gathering, reagents, quickly, master, punish · question |
| event\_say · 6 | e.message:findi("master") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/nektulos/Venenzi_Oberzendi.lua#L7) Kazen, Fecae, Lake, Rathetear, apprentices, illustrious, necromancer, yourself, teacher · directions, question |
| event\_say · 8 | e.message:findi("reagents") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/nektulos/Venenzi_Oberzendi.lua#L9) Miragul, following, footsteps, murmuring, studying, project |
| event\_say · 10 | e.message:findi("task") | [L11 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/nektulos/Venenzi_Oberzendi.lua#L11) Neriak, Slay, gathering, occasions, magician, reagents, another · request, hunt, gratitude |
| event\_say · 12 | e.message:findi("dark art") | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/nektulos/Venenzi_Oberzendi.lua#L13) truly, fool · conflict |
| event\_trade · 20 | Symbol of the Apprentice #20642 | [L21 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/nektulos/Venenzi_Oberzendi.lua#L21) \[task\] · consider, gathered, reagents, gaining, assume · question • QuestReward Twisted Symbol of the Apprentice #20643 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · 24 | Flowing Black Robe #1320 | [L25 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/nektulos/Venenzi_Oberzendi.lua#L25) Najena, Neriak, Kazen, Don't, worthwhile, anything, reagents, treating, forget · request, hunt, gratitude · variable • QuestReward Rolling Stone Moss #20649 · XP 500 · coin 0c 0s 0g 0p |
| event\_trade · 28>29 | player:IsSelfFound() \>= 1 or player:IsSoloOnly() \>= 1 → Words of Refuge #11819 + Words of Absorption #11820 + platinum 50 | QuestReward Spell: Harmshield #15199 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 33>34 | player:IsSelfFound() \>= 1 or player:IsSoloOnly() \>= 1 → Words of Requisition #11865 + Words of Acquisition (Beza) #11866 + platinum 50 | QuestReward Spell: Invoke Death #16441 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 38>39 | player:IsSelfFound() \>= 1 or player:IsSoloOnly() \>= 1 → Words of Grappling #11867 + Words of Odus #11868 + platinum 50 | QuestReward Spell: Bond of Death #15456 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q02690

**Vol T-Vke** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/nektulos/Vol_T-Vke.lua)

**Inputs** · hail

Source text matches [T02459](../../zones/nektulos/t-nektulos.md#t02459). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.


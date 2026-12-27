# Warsliks Woods · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a shady goblin](#q05838) · [a shady smuggler](#q05839) · [an Iksar knight](#q05840) · [Captain Gideen](#q05825) · [Soulbinder Shakar](#q05826) · [Ssolet Dnaas](#q05827) · [Trooper Agash](#q05828) · [Trooper Gepwyz](#q05829) · [Trooper Kroniz](#q05830) · [Trooper Lunmiz](#q05831) · [Trooper Melzok](#q05832) · [Trooper Olon](#q05833) · [Trooper Roklon](#q05834) · [Trooper Syldon](#q05835) · [Trooper Walrun](#q05836) · [Warlord Vyzer](#q05837)

## Q05838

**a shady goblin** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/warslikswood/a_shady_goblin.lua)

NPC candidates 79056

**Inputs** · hail / contact

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 6>7 | player:HasItem(5728) → e.message:findi("hail") | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/warslikswood/a_shady_goblin.lua#L8) contact, movin', waste, best |
| event\_say · 6>9 | player:HasItem(5728) → e.message:findi("contact") | [L10 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/warslikswood/a_shady_goblin.lua#L10) Hum, Skargus, insignia, gave, note · question |
| event\_trade · 18 | Drogan Warlord's Insignia #6475 + Forged Note to Courier #6471 | [L19 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/warslikswood/a_shady_goblin.lua#L19) Errm, Skargus, Ooooh, Gah, puzzlement, concerned, obviously, courier, finally · request • QuestReward Report to Skargus #6474 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q05839

**a shady smuggler** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/warslikswood/a_shady_smuggler.lua)

NPC candidates 1501013

**Inputs** · hail / Smuggler / Heartsting / reagents / fire beetle eye

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/warslikswood/a_shady_smuggler.lua#L3) See source |
| event\_say · 4 | e.message:findi("Smuggler") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/warslikswood/a_shady_smuggler.lua#L5) smuggler, idea · request, question |
| event\_say · 6 | e.message:findi("Heartsting") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/warslikswood/a_shady_smuggler.lua#L7) Heartsting, extracted, properly, valuable, venom · question |
| event\_say · 8 | e.message:findi("reagents") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/warslikswood/a_shady_smuggler.lua#L9) You're, reagents, looking, mayhaps, beetle, exotic · question |
| event\_say · 10 | e.message:findi("fire beetle eye") | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/warslikswood/a_shady_smuggler.lua#L11) happily, beetle, course, scarab, trade · question |
| event\_trade · 18 | Heartsting Concentrate #851 | [L19 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/warslikswood/a_shady_smuggler.lua#L19) Aaahah, delivering, delivered, masters, waiting, course · gratitude • QuestReward Smuggled Shipment #849 · exp 1000 |
| event\_trade · 21 | Scarab Eye #13847 + Scarab Eye #13847 | [L22 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/warslikswood/a_shady_smuggler.lua#L22) Perfect, Beautiful, researching, specimens, eggheads, home, love • QuestReward Fire Beetle Eye #10307 |
| event\_trade · 24 | otherwise | return\_items NPC, player, e.trade |

## Q05840

**an Iksar knight** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/warslikswood/an_Iksar_knight.lua)

NPC candidates 79112

**Inputs** · hail / chalp diagram / retrieve some spells / flarefire seeds

Source text matches [T05532](../../zones/warslikswood/t-warslikswood.md#t05532). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05825

**Captain Gideen** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/warslikswood/Captain_Gideen.lua)

NPC candidates 79083

**Inputs** · hail / goblin watchers

Source text matches [T05519](../../zones/warslikswood/t-warslikswood.md#t05519). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05826

**Soulbinder Shakar** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/warslikswood/Soulbinder_Shakar.lua)

NPC candidates 106117

**Inputs** · Hail / bind my soul

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("Hail") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/warslikswood/Soulbinder_Shakar.lua#L5) \[bind your soul\] · Order, Eternity, reincarnated, location, returns, member, bound · greeting · variable |
| event\_say · 6 | e.message:findi("bind my soul") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/warslikswood/Soulbinder_Shakar.lua#L7) Binding, return, soul · request, conflict • CastSpell 2049, player.ID, 0, 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q05827

**Ssolet Dnaas** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/warslikswood/Ssolet_Dnaas.lua)

NPC candidates 79098

**Inputs** · hail / search

Source text matches [T05520](../../zones/warslikswood/t-warslikswood.md#t05520). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05828

**Trooper Agash** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/warslikswood/Trooper_Agash.lua)

NPC candidates 79084

**Inputs** · hail

Source text matches [T05521](../../zones/warslikswood/t-warslikswood.md#t05521). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05829

**Trooper Gepwyz** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/warslikswood/Trooper_Gepwyz.lua)

NPC candidates 79087

**Inputs** · hail

Source text matches [T05522](../../zones/warslikswood/t-warslikswood.md#t05522). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05830

**Trooper Kroniz** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/warslikswood/Trooper_Kroniz.lua)

NPC candidates 79092

**Inputs** · hail

Source text matches [T05523](../../zones/warslikswood/t-warslikswood.md#t05523). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05831

**Trooper Lunmiz** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/warslikswood/Trooper_Lunmiz.lua)

NPC candidates 79085

**Inputs** · hail

Source text matches [T05524](../../zones/warslikswood/t-warslikswood.md#t05524). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05832

**Trooper Melzok** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/warslikswood/Trooper_Melzok.lua)

NPC candidates 79089

**Inputs** · hail

Source text matches [T05525](../../zones/warslikswood/t-warslikswood.md#t05525). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05833

**Trooper Olon** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/warslikswood/Trooper_Olon.lua)

NPC candidates 79086

**Inputs** · hail

Source text matches [T05526](../../zones/warslikswood/t-warslikswood.md#t05526). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05834

**Trooper Roklon** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/warslikswood/Trooper_Roklon.lua)

NPC candidates 79090

**Inputs** · hail / sign the restraining order

Source text matches [T05527](../../zones/warslikswood/t-warslikswood.md#t05527). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05835

**Trooper Syldon** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/warslikswood/Trooper_Syldon.lua)

NPC candidates 79088

**Inputs** · hail

Source text matches [T05528](../../zones/warslikswood/t-warslikswood.md#t05528). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05836

**Trooper Walrun** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/warslikswood/Trooper_Walrun.lua)

NPC candidates 79091

**Inputs** · hail

Source text matches [T05529](../../zones/warslikswood/t-warslikswood.md#t05529). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q05837

**Warlord Vyzer** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/warslikswood/Warlord_Vyzer.lua)

NPC candidates 79078

**Inputs** · hail / thieves / trooper reporting for duty

Source text matches [T05530](../../zones/warslikswood/t-warslikswood.md#t05530). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.


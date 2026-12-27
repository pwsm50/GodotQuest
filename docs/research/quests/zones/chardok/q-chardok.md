# Chardok · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[A mix](#q00598) · [a Reanimated Berserker](#q00613) · [a Reanimated Champion](#q00614) · [Clanging sounds](#q00599) · [Grand Advisor Zum-uul](#q00600) · [Grand Herbalist Mak-ha](#q00601) · [Herald Telcha](#q00602) · [Historian Silren Di-zok](#q00597) · [Niblek](#q00603) · [Queen Velazul Di-zok](#q00604) · [The clang](#q00605) · [The cries](#q00606) · [The earth](#q00607) · [The musty](#q00608) · [The sounds](#q00609) · [The stench](#q00610) · [The thick](#q00611) · [Your feet splash](#q00612)

## Q00598

**A mix** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/chardok/A_mix.lua)

NPC candidates 103210

Source text matches [T00469](../../zones/chardok/t-chardok.md#t00469). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00613

**a Reanimated Berserker** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/chardok/a_Reanimated_Berserker_.lua)

NPC candidates 103093

Source text matches [T00482](../../zones/chardok/t-chardok.md#t00482). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00614

**a Reanimated Champion** · other · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/chardok/a_Reanimated_Champion_.lua)

NPC candidates 103144

Source text matches [T00483](../../zones/chardok/t-chardok.md#t00483). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00599

**Clanging sounds** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/chardok/Clanging_sounds.lua)

NPC candidates 103196

Source text matches [T00470](../../zones/chardok/t-chardok.md#t00470). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00600

**Grand Advisor Zum-uul** · say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/chardok/Grand_Advisor_Zum-uul.lua)

NPC candidates 103046

**Inputs** · hail / herbalist \| mak\`ha \| ritual / offer my life

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 10 | quest\_data.fed\_the\_gardens == "done" | [L11 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/chardok/Grand_Advisor_Zum-uul.lua#L11) ignores |
| event\_say · 12 | e.message:findi("hail") | [L13 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/chardok/Grand_Advisor_Zum-uul.lua#L13) disdainfully, direction, business, glaces |
| event\_say · 14>15 | e.message:findi("herbalist") or e.message:findi("mak\`ha") or e.message:findi("ritual") → is\_level\_requirement\_met | [L16 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/chardok/Grand_Advisor_Zum-uul.lua#L16) \[offer your life\] · Grand, Herbalist, Mak, Dizok, gardens, service, minion, nicely, offer · question |
| event\_say · 14>17 | e.message:findi("herbalist") or e.message:findi("mak\`ha") or e.message:findi("ritual") → otherwise | [L18 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/chardok/Grand_Advisor_Zum-uul.lua#L18) Leave, worthless, sight · standing · variable |
| event\_say · 20>21 | e.message:findi("offer my life") and is\_level\_requirement\_met → NPC:IsCasting() | [L22 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/chardok/Grand_Advisor_Zum-uul.lua#L22) Can't, minion, busy · question |
| event\_say · 20>23 | e.message:findi("offer my life") and is\_level\_requirement\_met → otherwise | [L25 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/chardok/Grand_Advisor_Zum-uul.lua#L25) Dizok, anticipation, essence, gardens, remains, minion · directions • set\_global "fed\_the\_gardens", "done", 1, "D7" • Faction Brood of Di\`Zok #451 1 • Faction Sarnak Collective #307 1 • Faction Goblins of Mountain Death #259 -1 • QuestReward none · XP 1 · coin 0c 0s 0g 0p • CastSpell 1768, player.ID |

## Q00601

**Grand Herbalist Mak-ha** · say, dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/chardok/Grand_Herbalist_Mak-ha.lua)

NPC candidates 103051

**Inputs** · hail / serve

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 9>10 | e.message:findi("hail") → is\_level\_requirement\_met | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/chardok/Grand_Herbalist_Mak-ha.lua#L11) \[serve\] · Dizok, specimen, gardens, fitter, serve, fine · question · variable |
| event\_say · 9>12 | e.message:findi("hail") → otherwise | [L13 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/chardok/Grand_Herbalist_Mak-ha.lua#L13) ignoring, looks, peers, down, goes |
| event\_say · 15 | e.message:findi("serve") and is\_level\_requirement\_met | [L16 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/chardok/Grand_Herbalist_Mak-ha.lua#L16) Even, Dizok, Grand, Advisor, Zum, themselves, excellent, wonderful, members, prepare |

## Q00602

**Herald Telcha** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/chardok/Herald_Telcha.lua)

NPC candidates 103027

**Inputs** · hail / aid / cause / token / serve the sarnak

Source text matches [T00471](../../zones/chardok/t-chardok.md#t00471). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00597

**Historian Silren Di-zok** · trade, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/chardok/%23Historian_Silren_Di-zok.lua)

Source text matches [T00468](../../zones/chardok/t-chardok.md#t00468). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00603

**Niblek** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/chardok/Niblek.lua)

NPC candidates 103125

**Inputs** · hail / treasure / jewelry

Source text matches [T00472](../../zones/chardok/t-chardok.md#t00472). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00604

**Queen Velazul Di-zok** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/chardok/Queen_Velazul_Di-zok.lua)

NPC candidates 103055

**Inputs** · hail / service / additional components

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3>4 | player:GetFaction(NPC) \<= 1 → e.message:findi("hail") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/chardok/Queen_Velazul_Di-zok.lua#L5) \[service\] · Dizok, especially, handsomely, generous, striving, themself · gratitude, greeting |
| event\_say · 3>4>6 | player:GetFaction(NPC) \<= 1 → e.message:findi("hail") → player.Level \>= 55 and (player:IsSelfFound() == 1 or player:IsSoloOnly() == 1) | [L7 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/chardok/Queen_Velazul_Di-zok.lua#L7) Grand, Herbalist, Mak, momentarily, broodlings, capable, gardens, special · directions |
| event\_say · 3>9 | player:GetFaction(NPC) \<= 1 → e.message:findi("service") | [L10 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/chardok/Queen_Velazul_Di-zok.lua#L10) \[additional components\] · Gather, Charasis, Urn, additional, broodlings, components, journey, require · request, directions, standing |
| event\_say · 3>11 | player:GetFaction(NPC) \<= 1 → e.message:findi("additional components") | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/chardok/Queen_Velazul_Di-zok.lua#L12) Sebilis, Sinew, Urn, Regal, Band, Bathezid, broodlings, portion, service, dragon, fallen · request, gratitude, standing |
| event\_trade · 22 | player:GetFaction(NPC) \<= 1 and Spirit Wracked Urn #6477 + Undead Dragon Sinew #6478 + Regal band of Bathezid #5727 | [L23 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/chardok/Queen_Velazul_Di-zok.lua#L23) Amazing, impossible, returned, trophies, against, minion · gratitude, standing • Faction Brood of Di\`Zok #451 3 • Faction Sarnak Collective #307 3 • Faction Goblins of Mountain Death #259 -1 • QuestReward Spirit Wracked Cord #5723 + Regal band of Bathezid #5727 · exp 100000 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q00605

**The clang** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/chardok/The_clang.lua)

NPC candidates 103161

Source text matches [T00474](../../zones/chardok/t-chardok.md#t00474). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00606

**The cries** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/chardok/The_cries.lua)

NPC candidates 103160

Source text matches [T00475](../../zones/chardok/t-chardok.md#t00475). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00607

**The earth** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/chardok/The_earth.lua)

NPC candidates 103178

Source text matches [T00476](../../zones/chardok/t-chardok.md#t00476). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00608

**The musty** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/chardok/The_musty.lua)

NPC candidates 103168

Source text matches [T00477](../../zones/chardok/t-chardok.md#t00477). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00609

**The sounds** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/chardok/The_sounds.lua)

NPC candidates 103176

Source text matches [T00478](../../zones/chardok/t-chardok.md#t00478). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00610

**The stench** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/chardok/The_stench.lua)

NPC candidates 103187

Source text matches [T00479](../../zones/chardok/t-chardok.md#t00479). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00611

**The thick** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/chardok/The_thick.lua)

NPC candidates 103174

Source text matches [T00480](../../zones/chardok/t-chardok.md#t00480). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00612

**Your feet splash** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/chardok/Your_feet_splash.lua)

NPC candidates 103213

Source text matches [T00481](../../zones/chardok/t-chardok.md#t00481). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.


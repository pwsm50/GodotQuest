# Mines of Droga · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a goblin traitor](#q00781) · [an angry goblin](#q00782) · [an enslaved iksar](#q00783) · [an Iksar slave](#q00777) · [an Iksar slave](#q00778) · [Jeren Manri](#q00779) · [Warlord Skargus](#q00780)

## Q00781

**a goblin traitor** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/droga/a_goblin_traitor.lua)

NPC candidates 81117

**Inputs** · hail / plan / evidence

Source text matches [T00641](../../zones/droga/t-droga.md#t00641). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00782

**an angry goblin** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/droga/an_angry_goblin.lua)

NPC candidates 81464

**Inputs** · hail

Source text matches [T00642](../../zones/droga/t-droga.md#t00642). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00783

**an enslaved iksar** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/droga/an_enslaved_iksar.lua)

NPC candidates 81008

**Inputs** · hail / Vok Na Zov / kaesora library / stupendous contraption / contraption needle / pen keys

Source text matches [T00643](../../zones/droga/t-droga.md#t00643). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00777

**an Iksar slave** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/droga/81003.lua)

NPC candidates 81003

**Inputs** · hail / veltar / rinmark sent me / coppernickel

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2>3 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("hail") | [L4 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/droga/81003.lua#L4) definitely, unfamiliar, different, shackles, design |
| event\_say · 2>5 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("veltar") | [L6 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/droga/81003.lua#L6) \[sent\] · shines, soiled, glint, face, hope · directions, question |
| event\_say · 2>7 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("rinmark sent me") | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/droga/81003.lua#L8) \[coppernickel key\] · coppernickel, required, shackles, release, shackle · request, directions, gratitude |
| event\_say · 2>9 | eq.is\_the\_ruins\_of\_kunark\_enabled() → e.message:findi("coppernickel") | [L10 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/droga/81003.lua#L10) Part, chattering, recognized, overheard, remainder, combined |
| event\_say · 12>13 | otherwise → e.message:findi("hail") | [L14 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/droga/81003.lua#L14) definitely, unfamiliar, different, shackles, design |
| event\_trade · - | — | [L21 stored text](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/droga/81003.lua#L21) coppernickel, shackles, deliver, shackle, bronze · request, gratitude, trade |
| event\_trade · 23 | A Coppernickel Key #12839 + Shackle of Bronze #4195 + Shackle of Copper #4194 | [L24 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/droga/81003.lua#L24) coppernickel, darkness, shackles, removes, shackle • QuestReward Shackle of Steel #4196 · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q00778

**an Iksar slave** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/droga/81469.lua)

NPC candidates 81469

**Inputs** · hail / name / veltar

Source text matches [T00638](../../zones/droga/t-droga.md#t00638). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00779

**Jeren Manri** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/droga/Jeren_Manri.lua)

NPC candidates 81116

**Inputs** · Hail

Source text matches [T00639](../../zones/droga/t-droga.md#t00639). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00780

**Warlord Skargus** · trade, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/droga/Warlord_Skargus.lua)

NPC candidates 81006

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 1, 600000 |
| event\_timer · - | — | depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |


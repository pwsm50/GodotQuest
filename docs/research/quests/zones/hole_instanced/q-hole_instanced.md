# The Hole (Instanced) · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Caradon](#q01900) · [Ghost of Glohnor](#q01901) · [High Scale Kirn](#q01899) · [Jaeil the Wretched](#q01902) · [Kejar the Mighty](#q01903) · [Polzin Mrid](#q01904)

## Q01900

**Caradon** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hole_instanced/Caradon.lua)

NPC candidates 39069

**Inputs** · Hail / Who is Kyrenna / Where is Kyrenna

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3>4 | player:GetFactionValue(NPC) \> -83 → e.message:findi("Hail") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hole_instanced/Caradon.lua#L5) Kyrenna, companion, hellish, trapped, place |
| event\_say · 3>6 | player:GetFactionValue(NPC) \> -83 → e.message:findi("Who is Kyrenna") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hole_instanced/Caradon.lua#L7) Kyrenna, Glohnor, Valiant, attempted, corpse, deaths, revive, rushed |
| event\_say · 3>8 | player:GetFactionValue(NPC) \> -83 → e.message:findi("Where is Kyrenna") | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hole_instanced/Caradon.lua#L9) sentenced, freedom, betray, close, price · request, trade |
| event\_trade · 16 | player:GetFactionValue(NPC) \> -83 and Cell Key #14373 | [L17 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hole_instanced/Caradon.lua#L17) Kyrenna, free • AddToHateList player, 1 • spawn2 Kyrenna · 39155, 0, 0, -195.8, 426.6, -213.9, 115 • Faction Truespirit #404 3 • attack player.Name |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01901

**Ghost of Glohnor** · trade, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hole_instanced/Ghost_of_Glohnor.lua)

NPC candidates 39054

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | Dark Shroud #14377 | spawn2 Mummy\_of\_Glohnor · 39165, 0, 0, 464.4, 819, -678, 125 • Faction Truespirit #404 7 • depop\_with\_timer |

## Q01899

**High Scale Kirn** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hole_instanced/%23High_Scale_Kirn_.lua)

NPC candidates 39161

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | player:GetFactionValue(NPC) \>= 700 and Icon of the High Scale #1671 | [L5 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hole_instanced/%23High_Scale_Kirn_.lua#L5) High, Scale, Kirn, However, Defend, venomously, continues, chuckles, remember, speaking · request, conflict, question • Faction Truespirit #404 100 • QuestReward none · XP 100000 · coin 0c 0s 0g 0p • AddToHateList player, 1 • spawn2 #High\_Scale\_Kirn · 39083, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |
| event\_trade · - | — | return\_items NPC, player, e.trade, false |
| event\_trade · 12 | returned | [L13 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hole_instanced/%23High_Scale_Kirn_.lua#L13) dedication, discuss, matters, cause, prove |

## Q01902

**Jaeil the Wretched** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hole_instanced/Jaeil_the_Wretched.lua)

NPC candidates 39041

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity NPC.X - 20, NPC.X + 20, NPC.Y - 20, NPC.Y + 20 |
| event\_enter · - | — | set\_timer "chatter", 10000 |
| event\_exit · - | — | stop\_timer "chatter" |
| event\_timer · 16 | e.timer == "chatter" | [L17 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hole_instanced/Jaeil_the_Wretched.lua#L17) pathetically, reflection, pitifully, whimpers, catches • [L18 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hole_instanced/Jaeil_the_Wretched.lua#L18) occasionally, reflection, gibbering, scratches, flapping |
| event\_trade · 24 | Shiny Tin Bowl #17860 | [L25 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hole_instanced/Jaeil_the_Wretched.lua#L25) reflection, fiercely, seeming, bundle, energy • AddToHateList player, 1 • spawn2 Jaeil\_the\_Insane · 39154, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer • stop\_timer "chatter" |
| event\_trade · - | — | return\_items NPC, player, e.trade |
| event\_death\_complete · - | — | stop\_timer "chatter" |

## Q01903

**Kejar the Mighty** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hole_instanced/Kejar_the_Mighty.lua)

NPC candidates 39131

**Inputs** · hail / lost

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hole_instanced/Kejar_the_Mighty.lua#L3) \[lost\] · looking, lost, talk |
| event\_say · 4 | e.message:findi("lost") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hole_instanced/Kejar_the_Mighty.lua#L5) missing, reward, robes, lost · request, gratitude |
| event\_trade · 11 | Shining Metallic Robes #1360 | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hole_instanced/Kejar_the_Mighty.lua#L12) pleased, reward, found · gratitude • QuestReward pool Shiny Robe of the Underfoot #8960 \| Shiny Hunk of Metal #8961 · XP 5000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q01904

**Polzin Mrid** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hole_instanced/Polzin_Mrid.lua)

NPC candidates 39063

**Inputs** · hail / test of the phantasm / head of a serpent / essence of a ghost / essence of a vampire / sands of the mystic / sack

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hole_instanced/Polzin_Mrid.lua#L4) young · question |
| event\_say · 5 | e.message:findi("test of the phantasm") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hole_instanced/Polzin_Mrid.lua#L6) Head, collect, combine, essence, mystics, provide · request |
| event\_say · 7 | e.message:findi("head of a serpent") | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hole_instanced/Polzin_Mrid.lua#L8) Serpent, Iksar, Shissar, erradicated, creatures, reminants, accurate, actaully · request, directions |
| event\_say · 9 | e.message:findi("essence of a ghost") | [L10 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hole_instanced/Polzin_Mrid.lua#L10) Kindle, particular, succumbed, meaning, roaming, spirits · directions |
| event\_say · 11 | e.message:findi("essence of a vampire") | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hole_instanced/Polzin_Mrid.lua#L12) creatures, powerful, essence, possess, vampire |
| event\_say · 13 | e.message:findi("sands of the mystic") | [L14 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hole_instanced/Polzin_Mrid.lua#L14) Mystics, involving, powerful, magical, create, imbued · conflict |
| event\_say · 15 | e.message:findi("sack") | [L16 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hole_instanced/Polzin_Mrid.lua#L16) Jeb, provide, spoken, item, show |
| event\_trade · 22 | Jeb's Seal #10604 | [L23 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hole_instanced/Polzin_Mrid.lua#L23) Jeb, excellent, phantasm, already, spoken, ready · question • QuestReward An Enchanters Sack #17861 + Jeb's Seal #10604 |
| event\_trade · 25 | A Sack For Polzin #10638 | [L26 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/hole_instanced/Polzin_Mrid.lua#L26) Jeb, complete, crafting, return, final, piece · request • Faction Truespirit #404 100 • QuestReward 4th Piece of Staff #10613 · XP 10000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |


# The Burning Wood · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a sarnak imitator](#q00426) · [Agent of Druzzil](#q00417) · [Atheling Plague](#q00418) · [Azdalin](#q00419) · [Entalon](#q00420) · [Faelin Bloodbriar](#q00421) · [Gylton](#q00422) · [Naxot Deepwater](#q00423) · [Slixin Klex](#q00424) · [Telin Darkforest](#q00425)

## Q00426

**a sarnak imitator** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/burningwood/a_sarnak_imitator.lua)

NPC candidates 87001

**Inputs** · hail / jeb lumsed / serpent / enchantment \| masters / modani / mizzle / nadia / polzin

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 5 | e.message:findi("hail") | [L6 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/burningwood/a_sarnak_imitator.lua#L6) hisses |
| event\_say · 7 | e.message:findi("jeb lumsed") | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/burningwood/a_sarnak_imitator.lua#L8) Use, enlightened, magic, truth, done, most · directions |
| event\_say · 9 | e.message:findi("serpent") | [L10 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/burningwood/a_sarnak_imitator.lua#L10) Krilan, Pedin, Serpent, Four, practitioners, enchanter, five-step, crafting, powerful |
| event\_say · 11 | e.message:findi("enchantment") or e.message:findi("masters") | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/burningwood/a_sarnak_imitator.lua#L12) Modani, Loni, Mizzle, Gepple, Nadia, Starfeast, Polzin, Mrid, understanding, enchanters, crafters, masters, plateau |
| event\_say · 13 | e.message:findi("modani") | [L14 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/burningwood/a_sarnak_imitator.lua#L14) Modani, illusions, location, careful, excited, outpost · directions, warning |
| event\_say · 15 | e.message:findi("mizzle") | [L16 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/burningwood/a_sarnak_imitator.lua#L16) Mizzle, Modani, enlightened, mastered, spoken, travel, gnome · directions |
| event\_say · 17 | e.message:findi("nadia") | [L18 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/burningwood/a_sarnak_imitator.lua#L18) Nadia, beautiful, explorers, relatives, arriving, defended |
| event\_say · 19 | e.message:findi("polzin") | [L20 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/burningwood/a_sarnak_imitator.lua#L20) Master, Phantasms, Hmm, Polzin, Erudin, Paineel, incident, however, native, heard, hope · directions |
| event\_trade · 26 | Copy of Notes #10603 | [L27 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/burningwood/a_sarnak_imitator.lua#L27) Stofo, Seek, Serpent, enchantment, collected, excellent, combine, journey · request, directions • [L28 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/burningwood/a_sarnak_imitator.lua#L28) collected, complete, combine, masters, provide · request, directions • QuestReward Jeb's Seal #10604 · XP 0 · coin 0c 0s 0g 0p |
| event\_trade · 30 | player.Level \>= 46 and player:GetFaction(NPC) \< 5 and A Bundle of Staves #10639 | [L31 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/burningwood/a_sarnak_imitator.lua#L31) Serpent, Use, worthy, bear, hard, path, trod · standing • QuestReward Staff of the Serpent #10650 · XP 15000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q00417

**Agent of Druzzil** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/burningwood/Agent_of_Druzzil.lua)

NPC candidates 1200021

**Inputs** · Hail / bod

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 4 | e.message:findi("Hail") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/burningwood/Agent_of_Druzzil.lua#L5) \[bodies\] · Talendor, Chardok, distribution, preventing, ethereal, specific, temporal · greeting · variable |
| event\_say · 6 | e.message:findi("bod") | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/burningwood/Agent_of_Druzzil.lua#L7) Allow, can't, body · directions, question • CastSpell 982, player.ID, 0, 1 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q00418

**Atheling Plague** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/burningwood/Atheling_Plague.lua)

NPC candidates 87101

**Inputs** · hail / sisters of scale / obtain the skull

Source text matches [T00295](../../zones/burningwood/t-burningwood.md#t00295). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00419

**Azdalin** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/burningwood/Azdalin.lua)

NPC candidates 87006

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 4 | e.joined | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/burningwood/Azdalin.lua#L5) Foolish, Azdalin, adventurer, nothing · conflict |
| event\_combat · 4>6 | e.joined → random\_result \< 21 | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/burningwood/Azdalin.lua#L7) always, worst · request · variable |
| event\_combat · 4>8 | e.joined → random\_result \< 41 | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/burningwood/Azdalin.lua#L9) really, hate · variable |
| event\_combat · 4>10 | e.joined → otherwise | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/burningwood/Azdalin.lua#L11) affront, senses · variable |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q00420

**Entalon** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/burningwood/Entalon.lua)

NPC candidates 87004

**Inputs** · hail / quest

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 2 | e.message:findi("hail") | [L3 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/burningwood/Entalon.lua#L3) \[quest\] · Fortunately, opportunity, preoccupied, approach, master's, smiles · request |
| event\_say · 4 | e.message:findi("quest") | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/burningwood/Entalon.lua#L5) Jarldyn, Fier, Dal, scribblings, forewarned, rightfully, illegible, audience · request, directions |
| event\_trade · 11 | Scribblings #12990 + Stoneleer Emerald Plume #12755 | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/burningwood/Entalon.lua#L12) Fool, audience, granted, master, sarnak, noble · standing, conflict • QuestReward none · XP 5000 · coin 0c 0s 0g 0p • MovePC 87, -4039, 6280, -53 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q00421

**Faelin Bloodbriar** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/burningwood/Faelin_Bloodbriar.lua)

NPC candidates 87019

**Inputs** · hail

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "depop", 1800000 |
| event\_timer · - | — | stop\_timer "depop" |
| event\_timer · - | — | depop |
| event\_say · 11 | e.message:findi("hail") | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/burningwood/Faelin_Bloodbriar.lua#L12) Didn't, finishing, strength, closer, thanks, trial · gratitude, question |
| event\_trade · 18 | player.Level \>= 46 and Refined Ancient Sword #20481 | [L19 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/burningwood/Faelin_Bloodbriar.lua#L19) Nature's, Balance, Innoruuk's, Xanuusus, crossguard, exhaustion, collapses, shattered, weakening · request, gratitude · variable • QuestReward Swiftwind #20487 · XP 1000000 · coin 0c 0s 0g 0p • depop |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q00422

**Gylton** · trade, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/burningwood/Gylton.lua)

NPC candidates 87070

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 4 | e.joined | [L5 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/burningwood/Gylton.lua#L5) perish, realm, kept, weak |
| event\_combat · 4>6 | e.joined → random\_result \< 21 | [L7 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/burningwood/Gylton.lua#L7) always, worst · request · variable |
| event\_combat · 4>8 | e.joined → random\_result \< 41 | [L9 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/burningwood/Gylton.lua#L9) really, hate · variable |
| event\_combat · 4>10 | e.joined → otherwise | [L11 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/burningwood/Gylton.lua#L11) affront, senses · variable |
| event\_death\_complete · - | — | [L17 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/burningwood/Gylton.lua#L17) Xyl, blasphemous, trembles, brother, ground, slams · hunt |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q00423

**Naxot Deepwater** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/burningwood/Naxot_Deepwater.lua)

NPC candidates 87002

**Inputs** · hail

Source text matches [T00298](../../zones/burningwood/t-burningwood.md#t00298). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00424

**Slixin Klex** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/burningwood/Slixin_Klex.lua)

NPC candidates 87047

**Inputs** · hail / burning / tribe / medallion / pieces

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("hail") | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/burningwood/Slixin_Klex.lua#L4) burning, land · question |
| event\_say · 5 | e.message:findi("burning") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/burningwood/Slixin_Klex.lua#L6) Fiery, Rock, Death, destruction, splintering, weakened, burning, crushed · conflict |
| event\_say · 7 | e.message:findi("tribe") | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/burningwood/Slixin_Klex.lua#L8) Obulus, medallion, forests, people, symbol, hills |
| event\_say · 9 | e.message:findi("medallion") | [L10 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/burningwood/Slixin_Klex.lua#L10) Medallion, Obulus, Symbol, Broken, together, forests, longer, people, pieces · request, directions |
| event\_say · 11 | e.message:findi("pieces") | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/burningwood/Slixin_Klex.lua#L12) Hhhhh, Three, Sselot, Another, Trakanons, Dreadlands, skeleton, purpose, torment, pieces, rotted · request |
| event\_trade · 18 | Piece of a medallion #19956 + Piece of a medallion #19957 + Piece of a medallion #19958 | [L19 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/burningwood/Slixin_Klex.lua#L19) Ssssss, Maybe, suffered, peoples, thought, torment, useless · directions, conflict • QuestReward Medallion of the Obulus #19953 · XP 1000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q00425

**Telin Darkforest** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/burningwood/Telin_Darkforest.lua)

NPC candidates 87082

**Inputs** · hail / what are you doing \| demon / answers / evil / suspect / innoruuk / action

Source text matches [T00300](../../zones/burningwood/t-burningwood.md#t00300). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.


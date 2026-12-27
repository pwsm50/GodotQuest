# Siren's Grotto · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a twitching swordfish](#i06520) · [Mistress of the Darkwater](#i06516) · [Mistress of the Darkwater](#i06517) · [player](#i06521) · [Ravaging Tsunami Elemental](#i06518) · [Wygrish](#i06519)

## I06520

**a twitching swordfish** · quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sirens/a_twitching_swordfish.lua)

NPC candidates 125074

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 5 | e.joined | set\_next\_hp\_event 25 |
| callback 14 · 11>12>15>16>18 | e.timer=="check" → math.random(4)==1 → ent:IsClient() → ent:CastToMob().Class == Class.RANGER and damage \> 0 → currclient:GetItemIDAt(Slot.Primary)==62646 | SummonItem ? #62643 • depop\_with\_timer |
| event\_hp · - | — | set\_timer "check", 15000 |
| event\_death · - | — | CastSpell 5688, NPC.HateRandom.ID |

## I06516

**Mistress of the Darkwater** · quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sirens/%2523%2523Mistress_of_the_Darkwater.lua)

NPC candidates 125045

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer "mistress", 3600\*1000 |
| event\_timer · - | — | stop\_timer "mistress" |
| event\_timer · - | — | depop |
| event\_death\_complete · - | — | set\_global "wiz\_epic\_mistress\_respawn", "1", 3, "H2" |

## I06517

**Mistress of the Darkwater** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sirens/%2523Mistress_of_the_Darkwater.lua)

NPC candidates 125045

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · 6 | el:IsMobSpawnedByNpcTypeID(125075) | depop |

## I06521

**player** · quest lead, shared · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sirens/player.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_loot · 5>7 | NPC:Class() == "Enchanter" and e.item.ID == 52961 → qglobals\["ench\_epic"\] ~= nil and qglobals\["ench\_epic"\] \>= "3" and qglobals\["ench\_epic\_sirens"\] == nil | spawn2 a\_chest · 283157, 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • set\_global "ench\_epic\_sirens", "1", 5, "F" |
| event\_enter\_zone · 20 | qglobals\["wiz\_epic\_mistress\_respawn"\] == nil and qglobals\["wiz\_epic\_wisp"\] == "1" and not el:IsMobSpawnedByNpcTypeID(125045) | unique\_spawn ##Mistress\_of\_the\_Darkwater · 125075, 0, 0, -49, 170, -53, 254 |

## I06518

**Ravaging Tsunami Elemental** · trade, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sirens/Ravaging_Tsunami_Elemental.lua)

NPC candidates 125071

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 7 | Vial of Elemental Binding #11304 | AddToHateList player, 1 • SummonItem Vial of Elemental Binding #11304 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06519

**Wygrish** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/sirens/Wygrish.lua)

Empty file. No dialogue inferred.


# The Grey · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[a boulder fiend](#i07106) · [a boulderling](#i07107) · [a creature](#i07108) · [A foreboding](#i07096) · [A plain](#i07097) · [a stone beast](#i07109) · [a Xakra Sei](#i07104) · [a Xakra Shah](#i07105) · [An airless](#i07098) · [Boulder](#i07094) · [Stonehand](#i07095) · [The sand](#i07100) · [The skin](#i07101) · [TRAP PH](#i07099) · [Trembling Earthquake Elemental](#i07102) · [Your breath](#i07103)

## I07106

**a boulder fiend** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thegrey/a_boulder_fiend.lua)

NPC candidates 171063

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'Depop', 120 \* 1000 |
| event\_combat · 6 | e.joined | stop\_timer 'Depop' |
| event\_combat · 8 | otherwise | set\_timer 'Depop', 120 \* 1000 |
| event\_timer · 14 | e.timer == 'Depop' | depop |

## I07107

**a boulderling** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thegrey/a_boulderling.lua)

NPC candidates 171055, 171053, 171054, 171060

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'Depop', 120 \* 1000 |
| event\_combat · 6 | e.joined | stop\_timer 'Depop' |
| event\_combat · 8 | otherwise | set\_timer 'Depop', 120 \* 1000 |
| event\_timer · 14 | e.timer == 'Depop' | depop |

## I07108

**a creature** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thegrey/a_creature.lua)

Empty file. No dialogue inferred.

## I07096

**A foreboding** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thegrey/A_foreboding.lua)

NPC candidates 171066

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity ex - 30, ex + 30, ey - 30, ey + 30, ez - 30, ez + 30 |
| event\_enter · - | — | [L9 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thegrey/A_foreboding.lua#L9) pyramid, deeper, tunnel, seems, lead |
| event\_enter · - | — | depop\_with\_timer |

## I07097

**A plain** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thegrey/A_plain.lua)

NPC candidates 171070

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity ex - 30, ex + 30, ey - 30, ey + 30, ez - 30, ez + 30 |
| event\_enter · - | — | [L9 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thegrey/A_plain.lua#L9) distance, extends, grey, void |
| event\_enter · - | — | depop\_with\_timer |

## I07109

**a stone beast** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thegrey/a_stone_beast.lua)

NPC candidates 171051

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'Depop', 120 \* 1000 |
| event\_combat · 6 | e.joined | stop\_timer 'Depop' |
| event\_combat · 8 | otherwise | set\_timer 'Depop', 120 \* 1000 |
| event\_timer · 14 | e.timer == 'Depop' | depop |

## I07104

**a Xakra Sei** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thegrey/a_Xakra_Sei.lua)

NPC candidates 171049

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'Depop', 120 \* 1000 |
| event\_combat · 6 | e.joined | stop\_timer 'Depop' |
| event\_combat · 8 | otherwise | set\_timer 'Depop', 120 \* 1000 |
| event\_timer · 14 | e.timer == 'Depop' | depop |

## I07105

**a Xakra Shah** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thegrey/a_Xakra_Shah.lua)

NPC candidates 171059, 171058

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'Depop', 120 \* 1000 |
| event\_combat · 6 | e.joined | stop\_timer 'Depop' |
| event\_combat · 8 | otherwise | set\_timer 'Depop', 120 \* 1000 |
| event\_timer · 14 | e.timer == 'Depop' | depop |

## I07098

**An airless** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thegrey/An_airless.lua)

NPC candidates 171072

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity ex - 30, ex + 30, ey - 30, ey + 30, ez - 30, ez + 30 |
| event\_enter · - | — | [L9 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thegrey/An_airless.lua#L9) seemingly, stretches, desert, devoid, front |
| event\_enter · - | — | depop\_with\_timer |

## I07094

**Boulder** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thegrey/%2523Boulder.lua)

NPC candidates 171069

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'Depop', 120 \* 1000 |
| event\_combat · 6 | e.joined | stop\_timer 'Depop' |
| event\_combat · 8 | otherwise | set\_timer 'Depop', 120 \* 1000 |
| event\_timer · 14 | e.timer == 'Depop' | depop |

## I07095

**Stonehand** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thegrey/%2523Stonehand.lua)

NPC candidates 171064

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_timer 'Depop', 120 \* 1000 |
| event\_combat · 6 | e.joined | stop\_timer 'Depop' |
| event\_combat · 8 | otherwise | set\_timer 'Depop', 120 \* 1000 |
| event\_timer · 14 | e.timer == 'Depop' | depop |

## I07100

**The sand** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thegrey/The_sand.lua)

Empty file. No dialogue inferred.

## I07101

**The skin** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thegrey/The_skin.lua)

NPC candidates 171067

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity ex - 30, ex + 30, ey - 30, ey + 30, ez - 30, ez + 30 |
| event\_enter · - | — | [L10 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thegrey/The_skin.lua#L10) reaction, tightens, vacuum, eyes |
| event\_enter · - | — | depop\_with\_timer |

## I07099

**TRAP PH** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thegrey/TRAP_PH.lua)

Empty file. No dialogue inferred.

## I07102

**Trembling Earthquake Elemental** · trade, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thegrey/Trembling_Earthquake_Elemental.lua)

NPC candidates 171048

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 4 | Vial of Elemental Binding #11304 | AddToHateList player, 1 • SummonItem Vial of Elemental Binding #11304 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I07103

**Your breath** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thegrey/Your_breath.lua)

NPC candidates 171061

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity ex - 30, ex + 30, ey - 30, ey + 30, ez - 30, ez + 30 |
| event\_enter · - | — | [L9 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/thegrey/Your_breath.lua#L9) airless, catches, space, step |
| event\_enter · - | — | depop\_with\_timer |


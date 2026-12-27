# chardokb · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[](#i00865) · [a leprous chokidai](#i00879) · [As you](#i00866) · [As you enter](#i00867) · [As you look](#i00868) · [As you pass](#i00869) · [As you push](#i00870) · [Baelin Xir-Rixoan](#i00871) · [Hooks](#i00872) · [Many](#i00873) · [Palardiag Dax-Kunoksan](#i00874) · [Silzok Foi-zarth](#i00875) · [You come](#i00876) · [You struggle](#i00877) · [Your feet](#i00878)

## I00865

**** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardokb/277127.lua)

NPC candidates 277127

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | spawn2 eq.ChooseRandom(277008,277032), 0, 0, NPC.X, NPC.Y, NPC.Z, NPC.Heading • depop\_with\_timer |

## I00879

**a leprous chokidai** · quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardokb/a_leprous_chokidai.lua)

NPC candidates 277123

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 3 | e.joined | set\_next\_hp\_event 25 |
| callback 12 · 9>10>13>14>16 | e.timer=="check" → math.random(4)==1 → ent:IsClient() → ent:CastToMob().Class == Class.RANGER and damage \> 0 → currclient:GetItemIDAt(Slot.Primary)==62648 | SummonItem ? #62645 • depop\_with\_timer |
| event\_hp · - | — | set\_timer "check", 15000 |
| event\_death · - | — | CastSpell 5688, NPC.HateRandom.ID |

## I00866

**As you** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardokb/As_you.lua)

NPC candidates 277124

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardokb/As_you.lua#L3) incantations, meditations, attention, continue, notice · trade • depop\_with\_timer |

## I00867

**As you enter** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardokb/As_you_enter.lua)

NPC candidates 277125

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardokb/As_you_enter.lua#L3) archway, leading, deeper, caves, chill • depop\_with\_timer |

## I00868

**As you look** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardokb/As_you_look.lua)

NPC candidates 277129

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardokb/As_you_look.lua#L3) bridge, jagged, clear, cross, watch • depop\_with\_timer |

## I00869

**As you pass** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardokb/As_you_pass.lua)

NPC candidates 277132

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardokb/As_you_pass.lua#L3) screaming, distance, heard, room • depop\_with\_timer |

## I00870

**As you push** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardokb/As_you_push.lua)

NPC candidates 277126

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardokb/As_you_push.lua#L3) adventuring, question, further, haunted, reason • depop\_with\_timer |

## I00871

**Baelin Xir-Rixoan** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardokb/Baelin_Xir-Rixoan.lua)

Empty file. No dialogue inferred.

## I00872

**Hooks** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardokb/Hooks.lua)

NPC candidates 277133

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardokb/Hooks.lua#L3) execution, ceiling, chamber, clearly, seems • depop\_with\_timer |

## I00873

**Many** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardokb/Many.lua)

NPC candidates 277134

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardokb/Many.lua#L3) scattered, planning, tactical, books, seems • depop\_with\_timer |

## I00874

**Palardiag Dax-Kunoksan** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardokb/Palardiag_Dax-Kunoksan.lua)

Empty file. No dialogue inferred.

## I00875

**Silzok Foi-zarth** · empty · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardokb/Silzok_Foi-zarth.lua)

Empty file. No dialogue inferred.

## I00876

**You come** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardokb/You_come.lua)

NPC candidates 277131

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardokb/You_come.lua#L3) containing, corridor, further, unclear, across · warning • depop\_with\_timer |

## I00877

**You struggle** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardokb/You_struggle.lua)

NPC candidates 277130

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardokb/You_struggle.lua#L3) numerous, balance, found, rocks, feet • depop\_with\_timer |

## I00878

**Your feet** · dialogue · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardokb/Your_feet.lua)

NPC candidates 277128

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 2 | e.joined | [L3 Emote](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/chardokb/Your_feet.lua#L3) submerged, become, waters, below, murky • depop\_with\_timer |


# The Dreadlands · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Baldric Slezaf](#q00773) · [Brother Balatin](#q00774) · [gem cutter skeleton](#q00776) · [Veltar](#q00775)

## Q00773

**Baldric Slezaf** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/dreadlands/Baldric_Slezaf.lua)

NPC candidates 86097

**Inputs** · Hail / symphony / snags / pages / lute \| forpar / music / repay

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_say · 3 | e.message:findi("Hail") | [L4 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/dreadlands/Baldric_Slezaf.lua#L4) Don't, wonderful, symphony, perform, place · greeting, question · variable |
| event\_say · 5 | e.message:findi("symphony") | [L6 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/dreadlands/Baldric_Slezaf.lua#L6) remembered, symphony, however, perform, dream |
| event\_say · 7 | e.message:findi("snags") | [L8 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/dreadlands/Baldric_Slezaf.lua#L8) Several, Maestro, However, discovered, beautiful, traveling, feelings, maestro' |
| event\_say · 9 | e.message:findi("pages") | [L10 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/dreadlands/Baldric_Slezaf.lua#L10) 24, 25, Without, Forpar, Fizfla, instrument, searching, symphony, crafted, finally |
| event\_say · 11 | e.message:findi("lute") or e.message:findi("forpar") | [L12 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/dreadlands/Baldric_Slezaf.lua#L12) Forpar, Fizfla, Anon, instruments, instrument, eccentric, enchanted, concerts · directions |
| event\_say · 13 | e.message:findi("music") | [L14 Say](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/dreadlands/Baldric_Slezaf.lua#L14) destroyed, missing, across, sheets, spread · request, directions |
| event\_say · 15 | e.message:findi("repay") | [L16 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/dreadlands/Baldric_Slezaf.lua#L16) Baldric, recognition, fantastic, wonderful, haunting, scabbard |
| event\_trade · 23 | player.Level \>= 46 and Maestro's Symphony Page 24 Top #20376 + Maestro's Symphony Page 24 Bottom #20383 + Maestros Symphony Page 25 #20377 + Mystical Lute #20538 | [L24 Emote](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/dreadlands/Baldric_Slezaf.lua#L24) gratitude, mystical, symphony, shocked, likes · request, gratitude · variable • QuestReward Singing Short Sword #20542 · XP 350000 · coin 0c 0s 0g 0p |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## Q00774

**Brother Balatin** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/dreadlands/Brother_Balatin.lua)

NPC candidates 86136

**Inputs** · hail / lost circle / true drape

Source text matches [T00634](../../zones/dreadlands/t-dreadlands.md#t00634). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00776

**gem cutter skeleton** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/dreadlands/gem_cutter_skeleton.lua)

NPC candidates 86119

**Inputs** · Hail / green gem / dufrenite

Source text matches [T00636](../../zones/dreadlands/t-dreadlands.md#t00636). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q00775

**Veltar** · trade, say, dialogue, quest lead · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/dreadlands/Veltar.lua)

NPC candidates 86092

**Inputs** · hail / tynnonium shackle / three virtues / patience / agility / peace of mind

Source text matches [T00635](../../zones/dreadlands/t-dreadlands.md#t00635). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.


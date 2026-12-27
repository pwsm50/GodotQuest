# Solusek's Eye · IdleQuest

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Marfen Binkdirple](#i06630) · [safetynet](#i06629)

## I06630

**Marfen Binkdirple** · trade, dialogue, quest lead · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soldunga/Marfen_Binkdirple.lua)

NPC candidates 31080

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 7 | Solusek Mining Company Invoice #20372 | [L8 Say](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soldunga/Marfen_Binkdirple.lua#L8) Bout, Thought, Baenar, Still, Anyway, beginnin', regards, special, detail, didn't · request, standing • SummonItem Mechanical Doll #20370 |
| event\_trade · - | — | return\_items NPC, player, e.trade |

## I06629

**safetynet** · other · [Source](https://github.com/brynnb/idlequest-content/blob/8371fc940b9b6a2d59eb3c401de5654a11db444b/effective/quests/soldunga/%2523safetynet.lua)

NPC candidates 31142

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity x - 5, x + 5, y - 5, y + 5 |


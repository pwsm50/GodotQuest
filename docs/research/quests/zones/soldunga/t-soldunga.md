# Solusek's Eye · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[Marfen Binkdirple](#t04566) · [player](#t04567) · [safetynet](#t04565)

## T04566

**Marfen Binkdirple** · trade, dialogue, quest lead · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soldunga/Marfen_Binkdirple.lua)

NPC candidates 31080

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_trade · 3 | Solusek Mining Company Invoice #20372 | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soldunga/Marfen_Binkdirple.lua#L4) Bout, Thought, Baenar, Still, Anyway, beginnin', regards, special, detail, didn't · request, standing • SummonCursorItem Mechanical Doll #20370 |

## T04567

**player** · shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soldunga/player.lua)

See the source for control flow or shared behavior.

## T04565

**safetynet** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/soldunga/%23safetynet.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_spawn · - | — | set\_proximity xloc - 5, xloc + 5, yloc - 5, yloc + 5 |
| event\_enter · - | — | MovePC 31, -485, -476, 73, 0 |


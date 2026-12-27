# Veeshan's Peak · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[guardian wurm](#t05431) · [Phara Dar](#t05430)

## T05431

**guardian wurm** · other · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/veeshan/guardian_wurm.lua)

NPC candidates 108506, 108520, 108521, 108522, 108523, 108524

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_death\_complete · 3 | math.random() \< 0.10 | spawn2 getRandomWurm(), 0, 0, event.self.X, event.self.Y, event.self.Z, event.self.Heading • getRandomWurm getRandomWurm |
| event\_death\_complete · 3>32 | math.random() \< 0.10 → math.random() \< 0.5 | spawn2 getRandomWurm(), 0, 0, event.self.X, event.self.Y, event.self.Z, event.self.Heading • getRandomWurm getRandomWurm |

## T05430

**Phara Dar** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/veeshan/Phara_Dar.lua)

NPC candidates 108510

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_signal · 2 | e.signal == 1 | [L3 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/veeshan/Phara_Dar.lua#L3) Attend, Ring, Sleeper, members, revenge, seeking, prison, surely |


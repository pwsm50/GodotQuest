# Sleeper's Tomb · TAKP

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[A wardstone](#t04561) · [A warning](#t04562) · [script init](#t04564) · [Sleeper](#t04563)

## T04561

**A wardstone** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/sleeper/A_wardstone.lua)

NPC candidates 128074

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · 3 | e.joined | [L4 Say](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/sleeper/A_wardstone.lua#L4) depart • CastSpell 863, player.ID, 0, 0 • depop\_with\_timer |

## T04562

**A warning** · dialogue · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/sleeper/A_warning.lua)

NPC candidates 128136

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| event\_combat · - | — | [L2 Emote](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/sleeper/A_warning.lua#L2) Norrath, Wurmkind, Sleeper, Council, imprisoned, dangerous, destroyed, vigilance, combined |
| event\_combat · - | — | depop\_with\_timer |

## T04564

**script init** · shared · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/sleeper/script_init.lua)

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| file · - | — | load\_encounter "Sleeper" |

## T04563

**Sleeper** · dialogue, encounter · [Source](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/sleeper/encounters/Sleeper.lua)

NPC candidates 128134, 128094

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| ControllerSignal · 62 | e.signal == 1 | [L81 Shout](https://github.com/EQMacEmu/quests/blob/32a97f184674f37eaba375fa0cbe50044386f6c8/sleeper/encounters/Sleeper.lua#L81) free • spawn2 #The\_Sleeper · SLEEPER\_TYPE, 0, 0, sleeper.X, sleeper.Y, sleeper.Z, sleeper.Heading, "Kerafyrm" • Depop • signal t, 1 |
| WaypointArrive · 109 | e.wp == NPC.MaxWp - 1 | signal A\_Guardian\_of\_the\_Shrine · GUARDIAN\_TYPE, 1 |
| WarderDeath · - | — | signal StaticShoutOne · CONTROLLER\_TYPE, 1, 25000 |
| event\_encounter\_load · - | — | register\_npc\_event "Sleeper" Event.death\_complete id WarderDeath |
| event\_encounter\_load · - | — | register\_npc\_event "Sleeper" Event.signal CONTROLLER\_TYPE ControllerSignal |
| event\_encounter\_load · - | — | register\_npc\_event "Sleeper" Event.waypoint\_arrive SLEEPER\_TYPE WaypointArrive |


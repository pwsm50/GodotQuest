# Sleeper's Tomb · Quarm

[Zone directory](../../README.md) · [How to read a branch](../../method.md) · [Other sources](../../zones.md)

[A wardstone](#q04808) · [A warning](#q04809) · [script init](#q04811) · [Sleeper](#q04810)

## Q04808

**A wardstone** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/sleeper/A_wardstone.lua)

NPC candidates 128074

Source text matches [T04561](../../zones/sleeper/t-sleeper.md#t04561). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04809

**A warning** · dialogue · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/sleeper/A_warning.lua)

NPC candidates 128136

Source text matches [T04562](../../zones/sleeper/t-sleeper.md#t04562). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04811

**script init** · shared · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/sleeper/script_init.lua)

Source text matches [T04564](../../zones/sleeper/t-sleeper.md#t04564). See that entry for the branches. Compare numeric rewards and faction values in this source’s evidence tables.

## Q04810

**Sleeper** · dialogue, encounter, partial · [Source](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/sleeper/encounters/Sleeper.lua)

NPC candidates 128134, 128094

| Handler · path | Conditions | Dialogue cues and outcomes |
|---|---|---|
| ControllerSignal · - | — | [L63 Shout](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/sleeper/encounters/Sleeper.lua#L63) Druzzil, Gods, rrrrraaaaaaaaaaaaaaah, strength, cherish, reality, regain · hunt, question |
| ControllerSignal · 66 | e.signal == 1 | [L85 Shout](https://github.com/SecretsOTheP/quests/blob/57bd492d5abf9961fa547fcfe53a775ea2ff3e25/sleeper/encounters/Sleeper.lua#L85) free • spawn2 #The\_Sleeper · SLEEPER\_TYPE, 0, 0, sleeper.X, sleeper.Y, sleeper.Z, sleeper.Heading, "Kerafyrm" • Depop • signal t, 1 |
| WaypointArrive · 113 | e.wp == NPC.MaxWp - 1 | signal A\_Guardian\_of\_the\_Shrine · GUARDIAN\_TYPE, 1 |
| WarderDeath · - | — | signal StaticShoutOne · CONTROLLER\_TYPE, 1, 25000 |
| event\_encounter\_load · - | — | register\_npc\_event "Sleeper" Event.death\_complete id WarderDeath |
| event\_encounter\_load · - | — | register\_npc\_event "Sleeper" Event.signal CONTROLLER\_TYPE ControllerSignal |
| event\_encounter\_load · - | — | register\_npc\_event "Sleeper" Event.waypoint\_arrive SLEEPER\_TYPE WaypointArrive |


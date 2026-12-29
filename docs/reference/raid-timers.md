# Timed attacks and their chat lines

Paul's own raids have attacks at fixed times. Each comes with a chat line that never changes, so that players can write programs that track them. Ordinary blows have no line. EverQuest's own bosses have none of this and keep their old ways.

## Where a program finds the lines

In the character's log, `logs/characters/<save-id>.log`. `/logs` shows the folder. The log gets every line, also those that a player hides on the screen.

```text
[2026-12-29T15:20:07.1234567-05:00] [Name] [sro] [Emote] Terrorantula swells and gurgles: GRRRGLGLGLGL-HSSSSSSH!
```

Everybody within 130 m of the creature gets the line, once for each attack, alone and on a server.

## Terrorantula

The clock starts when he begins to fight. It starts anew only when he has nobody left to hate, as after a wipe.

| Line | Attack | First | Then every |
| --- | --- | --- | --- |
| `Terrorantula clacks his fangs: KRRRK-TIK-TIK-TIK!` | Paralyzing Venom on whoever holds him, 2.5 seconds later | 5 s | 45 s |
| `Terrorantula swells and gurgles: GRRRGLGLGLGL-HSSSSSSH!` | [Venomous Cloud](terrorantula.md#the-cloud), 4 seconds later | 12 s | 30 s |
| `Terrorantula rears up and shrieks: SKREEEEEAAAAGH!` | He forgets whom he hates, at once | 60 s | 60 s |

If he is stunned or busy, an attack waits up to 8 seconds, and after that it is left out. The later ones keep their times. A kick or bash can break off the venom, but not the cloud.

## For new raids

`RaidRules.Timed` in `RaidMobs.cs` holds the times, `MobSpell.Noise` and `RaidRules.ForgetsNoise` the lines. The game of the player who holds the creature casts, all games keep the same clock, and whoever comes later gets it from the server.

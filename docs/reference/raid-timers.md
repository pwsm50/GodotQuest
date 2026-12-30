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

## Kerafyrm

The clock starts with the fight. [What to do](sleepers-tomb.md#the-fight) against each.

| Line | Attack | First | Then every |
| --- | --- | --- | --- |
| `Kerafyrm fixes his gaze: GRRRRRRROOOOH!` | Gaze of the Prismatic One on whoever holds him, 2 seconds later | 5 s | 20 s |
| `Kerafyrm draws in the light: HHHHHRRRRRMMMMMM!` | Prismatic Nova, 4.5 seconds later | 15 s | 40 s |
| `Kerafyrm spreads his wings: KRRRAAAAASSSSSHHHH!` | Shattered Light, 5 seconds later, below 85% health | 35 s | 40 s |
| `Kerafyrm breathes out: HAAAAAAAAAHHHH!` | Blight of Ages, 2.5 seconds later, below 50% health | 48 s | 40 s |
| `Kerafyrm tosses his head and looks for new prey: RRRAAAAUGH!` | He forgets whom he hates, at once | 50 s | 50 s |
| `Kerafyrm remembers all that was done to him: THIS ENDS NOW!` | His blows double, and grow with every minute | 15 min | |

## Nagafen and Vox in the Arena

The clock starts when the [fight in the Arena](dragon-flight.md) begins, and anew when nobody has fought them for 10 seconds. Vox does each move 2 seconds after Nagafen.

| Line | Attack | First | Then every |
| --- | --- | --- | --- |
| `Lord Nagafen draws a deep breath, and flames lick between his teeth.` `Lady Vox draws a deep breath, and frost creeps from her jaws.` | Breath, 1.8 seconds later | 4 s | 16 s |
| `Lord Nagafen's head snaps toward <name>!` `Lady Vox's head snaps toward <name>!` | Breath at that player, 1.2 seconds later. Who it is stays random | 8 s | 24 s |
| `Lord Nagafen's tail coils behind him.` `Lady Vox's tail coils behind her.` | Tail rake, 0.9 seconds later | 12 s | 16 s |
| `Lord Nagafen rears back and spreads his wings wide.` `Lady Vox rears back and spreads her wings wide.` | Wing buffet, 0.9 seconds later | 16 s | 24 s |
| `Fire and frost rush together between the dragons!` | They are too close. Blasts after 1.5 seconds | when it happens | 1 s |
| `The air trembles, for one dragon bleeds more than the other!` | Their wounds are uneven. Blasts 2.5 seconds later | when it happens | 2.5 s |

What they shout besides changes from time to time and means nothing for a program. For the last two there is one line at the start, not one for each blast.

## For new raids

`RaidRules.Timed` in `RaidMobs.cs` holds the times (`ArenaFight.Times` for the Arena), `MobSpell.Noise` and `RaidRules.ForgetsNoise` the lines. The game of the player who holds the creature casts, all games keep the same clock, and whoever comes later gets it from the server.

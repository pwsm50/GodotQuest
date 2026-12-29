# Flying movements for the old dragon model

Writes `Scripts/World/Animations/DragonFlight.json`: turns of the bones of EverQuest's model `dra`, and nothing of EverQuest's own. The model and the two lairs are read from the prepared files.

```
export EQ_ASSETS=<folder with manifest.json>
WHO=nagafen python3 export_game.py nagafen.json
WHO=vox python3 export_game.py vox.json
```

The file in the game is both together: the loops and `escape_naggy` from the first, `escape_vox` from the second. Needs numpy.

`rig` reads the skeleton, `pose` turns a few numbers into a pose, `gait` and `clips2` hold the movements, `legs` swings legs and wings on springs, `escape` is the way out of a lair, `lair` finds floor and hole in the zone's collision.

# Greater Faydark population handoff

## Resume here

The importer, runtime bindings, floor tracking and save migration are implemented. Continue with weighted spawn groups below. Paul prefers short targeted checks and no screenshots for data work.

## Evidence and limits

- Paul’s minecraft-rpg-mmo at 5e1fa29515bd3ee994645ffdfff607e09eef78c0 contains src/main/resources/data/rpgmmo/eq/zone_spawns/gfaydark.json. This is a later ProjectEQ reconstruction. No launch server dump was verified. See [earlier pipeline research](zone-population-research.md).
- Run `node tools/import-gfay.cjs <path-to-source-json>` from the project root. The embedded output is Scripts/Game/Content/Gfaydark.population.json. The game needs no private repo checkout or temp files. Keep edits in the importer and regenerate.
- [EQ Atlas city](https://eqatlas.ca/map/kelethin) and [forest](https://eqatlas.ca/gfay) give platform functions, lifts and camp landmarks. [P99 zone](https://wiki.project1999.com/Zone_Greater_Faydark) provides a roster and location cross-checks. Brookrock at /loc 37, -121 corresponds to server X -120.14, Y 37.03 near ground. Orcflayer at server X 198, Y 942, Z 77 belongs above ground. Highmoon is at the Felwithe approach. Do not move every guard upstairs.
- From 382 records omit out-of-bounds 9520 and invisible trigger 58511. Exclude the later epic [Faelin](https://wiki.project1999.com/Faelin_Bloodbriar) alternate. Choose one repeatable weighted occupant per spawn, with a shaman at 9526. This does not reroll groups on respawn. Other later content may remain.
- Home arrays contain server X, Y, Z, heading in 512 units. Patrol arrays add pause seconds and an optional lift flag. The 234 ordered grids provide waypoints, not proof of launch-era movement modes or speeds. Grids 205 and 248 cross lift shafts. Omit unsupported cabin points and wait at landings before transferring. No moving cabin simulation.

## Geometry

P99 /loc lists Y then X. Stored coordinates are X then Y. Swap horizontal input to the scene matrix only in gfaydark. The local cache maps to (-Y, Z, X) × 0.3048 metres. Tested against godot-cache/gfaydark/collision.bin with barycentric triangle heights. In the initial 102-point sample, before correction 14 of 102 elevated spawn positions matched within five EQ units. After correction all 102 matched. Typical Z 77, 117.5 and 161 correspond to decks near 74, 114.4 and 158. Seek the closest floor to the feet about 0.94 m below the recorded origin. Highest-hit sampling can select a roof. Follow the previous elevation between points on sagging bridges. Recheck other zones independently.

## Runtime and save compatibility

- ClassicZoneContent.Gfaydark.cs owns existing quests, guilds and travel. ClassicZoneContent.GfaydarkPopulation.cs binds 17 existing dialogue/service IDs to real spawn points. Additional merchants have positions and names. Stock and merchant interactions beyond existing services still need research. Repeated mobs have unique save IDs and shared family kill credit in ContentRuntime.
- 380 imported actors plus two additions. The arsonist camp uses /loc 1958, 2271 from P99 with estimated stats and respawn. The local quest runner on the western approach is a compatibility exception. [P99 places the runner in Butcherblock](https://wiki.project1999.com/Orc_Runner_%28Felwithe%29). Move the quest there when that zone is populated.
- 234 grids, 4,800 waypoints. ContentRuntime caches routes, handles waypoint pauses and facing, waits five extra seconds before a lift transfer and follows the last surface height between waypoint corrections. Estimated speed is 1.55 m/s for guards and 1.65 otherwise. The 216 mob routes ending over 30 EQ units from their start reverse along the same path. Other routes loop. Sparse wilderness paths can still cross obstacles. Exact grid modes and avoidance need a separate source.
- EqZonePlacement handles the zone-specific axis swap. WorldSession.ClosestFloor and GameplaySession.GroundHeight keep the closest supported height. Elevated travel uses a narrower search. Unsupported seams retain the height hint.
- WorldSave.PopulationRevision 1 applies only to gfaydark. Legacy living authored actors reset to the new homes and HP pools. Matching dead IDs retain respawn timers. Debug spawns and player saves remain separate. Subsequent saves retain live routes and positions. No manual deletion needed.

## Next steps for weighted spawn groups

1. Update tools/import-gfay.cjs to retain every era-eligible NPC type and weight per spawn point. Verify named mobs and their placeholders against early sources. Review the forced shaman at 9526 before replacing it with a roll.
2. Roll once when a point first populates and again when its respawn timer expires. Keep the spawn point ID and route stable. Update the occupant's model, stats, combat state and quest credit together.
3. Save the selected NPC type alongside the stable point ID in WorldSave.cs. Restore living occupants without rerolling on reload or zone entry. Map existing saves to the previous fixed occupants where possible.
4. Preserve the existing Dead and Respawn fields. WorldSave.cs already saves and restores the remaining timer. Verify that reloading a dead point keeps it empty until expiry and triggers exactly one roll.
5. Use a seeded check for weighted outcomes, named and placeholder eligibility, single-choice groups and save round trips for both living and dead points.

## Verification

Latest headless run passed. Build had zero warnings and errors. All 382 spawns had collision within 10 cm of their resolved feet. All 104 elevated city positions in the wider runtime check matched a floor within 1.6 m of expected foot height, including all 62 imported merchant locations. City bounds for this check are |X| ≤ 900, |Y| ≤ 1100 and Z ≥ 70 in server units. All 234 grids loaded, eight quests remained and the 100-second patrol check reported no failures. No screenshots were taken. Save migration and performance with graphics enabled remain untested.

Run a normal build, then set `CAMP_CHECK_GFAY_ONLY=1` for one headless Godot process with `--headless --path . res://Scenes/Main.tscn -- --self-test`. Clear the variable afterward. The entry point is Scripts/App/CampCheckApp.cs. This requires the local populated zone cache. The check runs ContentSelfCheck, loads a bard, probes collision and advances 100 simulated seconds of patrols. It checks non-lift city patrols for major drops. It does not play through every grid or verify individual animations.

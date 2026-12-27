# Greater Faydark population handoff

## Resume here

Population, weighted groups and occupant persistence are implemented. Remaining research covers scripted conditions, historical rates and exact route modes. Paul prefers short targeted checks and no screenshots for data work.

## Evidence and limits

- Paul’s minecraft-rpg-mmo at 5e1fa29515bd3ee994645ffdfff607e09eef78c0 contains src/main/resources/data/rpgmmo/eq/zone_spawns/gfaydark.json. This is a later ProjectEQ reconstruction. No launch server dump was verified. See [earlier pipeline research](zone-population-research.md).
- Run `node tools/import-gfay.cjs <path-to-source-json>` from the project root. The embedded output is Scripts/Game/Content/Gfaydark.population.json. The game needs no private repo checkout or temp files. Keep edits in the importer and regenerate.
- [EQ Atlas city](https://eqatlas.ca/map/kelethin) and [forest](https://eqatlas.ca/gfay) give platform functions, lifts and camp landmarks. [P99 zone](https://wiki.project1999.com/Zone_Greater_Faydark) provides a roster and location cross-checks. Brookrock at /loc 37, -121 corresponds to server X -120.14, Y 37.03 near ground. Orcflayer at server X 198, Y 942, Z 77 belongs above ground. Highmoon is at the Felwithe approach. Do not move every guard upstairs.
- From 382 records omit out-of-bounds 9520 and invisible trigger 58511. Keep the old deterministic representative for legacy save IDs. The runtime rolls from eligible choices. Other later content may remain.
- Home arrays contain server X, Y, Z, heading in 512 units. Patrol arrays add pause seconds and an optional lift flag. The 234 ordered grids provide waypoints, not proof of launch-era movement modes or speeds. Grids 205 and 248 cross lift shafts. Omit unsupported cabin points and wait at landings before transferring. No moving cabin simulation.

## Geometry

P99 /loc lists Y then X. Stored coordinates are X then Y. Swap horizontal input to the scene matrix only in gfaydark. The local cache maps to (-Y, Z, X) × 0.3048 metres. Tested against godot-cache/gfaydark/collision.bin with barycentric triangle heights. In the initial 102-point sample, before correction 14 of 102 elevated spawn positions matched within five EQ units. After correction all 102 matched. Typical Z 77, 117.5 and 161 correspond to decks near 74, 114.4 and 158. Seek the closest floor to the feet about 0.94 m below the recorded origin. Highest-hit sampling can select a roof. Follow the previous elevation between points on sagging bridges. Recheck other zones independently.

## Runtime and save compatibility

- ClassicZoneContent.Gfaydark.cs owns existing quests, guilds and travel. ClassicZoneContent.GfaydarkPopulation.cs binds 17 existing dialogue/service IDs to real spawn points. Additional merchants have positions and names. Stock and merchant interactions beyond existing services still need research. Repeated mobs have unique save IDs and shared family kill credit in ContentRuntime.
- 380 imported actors plus two additions. The arsonist camp uses /loc 1958, 2271 from P99 with estimated stats and respawn. The local quest runner on the western approach is a compatibility exception. [P99 places the runner in Butcherblock](https://wiki.project1999.com/Orc_Runner_%28Felwithe%29). Move the quest there when that zone is populated.
- 244 routes, 4,850 waypoints including ten inferred loops. ContentRuntime caches routes, handles waypoint pauses and facing, waits five extra seconds before a lift transfer and follows the last surface height between waypoint corrections. Estimated speed is 1.55 m/s for guards and 1.65 otherwise. The 216 mob routes ending over 30 EQ units from their start reverse along the same path. Other routes loop. Sparse wilderness paths can still cross obstacles. Exact grid modes and avoidance need a separate source.
- EqZonePlacement handles the zone-specific axis swap. WorldSession.ClosestFloor and GameplaySession.GroundHeight keep the closest supported height. Elevated travel uses a narrower search. Unsupported seams retain the height hint.
- WorldSave.PopulationRevision 1 applies only to gfaydark. Legacy living authored actors reset to the new homes and HP pools. Matching dead IDs retain respawn timers. Debug spawns and player saves remain separate. Subsequent saves retain live routes and positions. No manual deletion needed.

## Weighted groups and named placeholders

- The importer preserves all 83 multi-entry groups. NpcDef.SelectOccupant rolls relative positive weights at creation and timer expiry. 54 points have multiple eligible types by default, including same-name variants. Guard variants retain their existing protected roles.
- 9152 is the static [Salani Tunfar / Kindl Lunsight](https://norrathcodex.com/npcs/54000) tavern point. Three Salani variants and Kindl have 25 weight each. The pair are attackable for cycling. Point 9526 now rolls 75% centurion and 25% shaman. The old shaman ID remains the stable point ID. Kill credit follows the actual occupant.
- 38061 is the seven-minute roaming pawn on grid 251. For epic-era rolls set CAMP_CHECK_EPIC_SPAWNS=1 before launching. The export gives Faelin Bloodbriar 30% versus the roughly 10% estimate on [P99](https://wiki.project1999.com/Faelin_Bloodbriar), which dates her to September 2000. Use export weights only in this optional mode. Existing occupants persist until death across setting changes. Quest hand-in despawn is outside this change.
- 28 drone points include Alania Peaceheart at weight zero. Leave disabled until a script or era-specific rule establishes a trigger. No inferred odds.
- WorldSave stores OccupantType per stable point together with HP, path progress, Dead and remaining Respawn. Old saves without a type use the original fixed representative until death. GameplaySession preloads saved types before registering combat and rendering. On a change the actor model is replaced and the combat slot retains its ID. Keep the original source keys and legacy representatives stable across future imports.

## Corrections from the seven mob reports

- Greater Faydark and Crushbone use the user's orcch0101.png variant across all orc body parts. Greater Faydark widows use skin 01, including hatchlings. Compare [Crushbone orc pawn](https://www.pqdi.cc/npc/58001), [large widow](https://www.pqdi.cc/npc/54189) and [widow hatchling](https://www.pqdi.cc/npc/54023). ContentWorldRenderer selects the regional variant, EqGltfLoader resolves each local PNG and NearMobTemplate separates the packed skin cache. This leaves default orcs elsewhere alone. Crushbone still uses the fallback population.
- tools/import-gfay.cjs maps 49 Kelethin merchants and Banker Willaen from guard race 112 to gender-specific Wood Elf models. Guard posts retain their original models. Keep this rule for weighted choices.
- Spawn points 9171, 9178, 9186 and 9516 lack source grids. Negative grid IDs identify local five-point loops inferred from the zone collision mesh. Point 9516 roams only when the bat is selected. Expect 243 or 244 simultaneous routes depending on that roll. Check both on save/load and respawn.
- Walking actors with only run clips now use the run animation at walking speed. The inverse fallback handles walk-only models. Mob reports include active clip names and body texture filenames for future diagnosis.

## Corrections from the second batch of mob reports

- Race 91 maps to model all in the importer. It was liz, the lizard man.
- NearMobTemplate.FlightBounds merges idle, walk and run frames so bats clear the ground through the whole wing cycle. Bat waypoint waits are capped at three seconds, including waits in existing saves.
- Models bat, nbt, drk and spi play their only gait at full rate when walking.
- Spawn points 9381, 9225, 9530, 9531, 9533 and 9536 have no source grid. ClassicZoneContent.GfaydarkPopulation.cs gives each an inferred five-point loop within about nine metres of home. These are local guesses, not imported routes.
- ContentWorldRenderer.Priest.cs dresses point 9367. [TAKP](https://allaclone.takproject.net/npc.php?id=54063) lists texture 11 and face 4. [Robe of Discord](https://www.pqdi.cc/item/10175) is material 11, the clk05 textures on the robe geometry in hum_00.gltf. [Staff of Discord](https://www.pqdi.cc/item/11028) is IT29. The target portrait still shows the undressed body.
- The orc legionnaire keeps its 12% chance at /loc 1860, -217, which matches a published spawn record. That record does not establish launch odds.

## Verification

Scripts/Diagnostics/FaydarkSpawnChecks.cs runs in the same headless check. The seeded 10,000 draws per group gave 2,525 shamans, 2,505 Kindl and 3,000 Faelin with the optional epic pool. Checked default exclusions, legacy selections, family credit and temporary save round trips for a living centurion variant and a dead point through timer expiry. See the [research prompt](claude-zone-research-prompt.md) for parallel work on other zones.

Latest headless run passed. Build had zero warnings and errors. All 382 spawns had collision within 10 cm of their resolved feet. All 104 elevated city positions in the wider runtime check matched a floor within 1.6 m of expected foot height, including all 62 imported merchant locations. City bounds for this check are |X| ≤ 900, |Y| ≤ 1100 and Z ≥ 70 in server units. All 244 routes loaded, eight quests remained and the 100-second patrol check reported no failures. No screenshots were taken. Save migration and performance with graphics enabled remain untested.

Run a normal build, then set `CAMP_CHECK_GFAY_ONLY=1` for one headless Godot process with `--headless --path . res://Scenes/Main.tscn -- --self-test`. Clear the variable afterward. The entry point is Scripts/App/CampCheckApp.cs. This requires the local populated zone cache. The check runs ContentSelfCheck, loads a bard, probes collision and advances 100 simulated seconds of patrols. It checks non-lift city patrols for major drops. It also checks loaded skin filenames, Wood Elf services, the moving widow clip, four flying bats and both occupants at point 9516. Full route traversal and rendered appearance remain manual checks.

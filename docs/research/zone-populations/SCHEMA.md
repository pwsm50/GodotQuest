# Dataset fields

Each folder in `zones/` holds `takp.json`, `peq.json`, `rares.json`, `checks.json` and a generated `README.md`. Hand-written pages are `research.md`, `quillmane.md` and `curated.json`. JSON Schemas are in [schema/](schema/zone-population.schema.json), and source revisions are in [tools/sources.json](tools/sources.json).

**These files record later emulator databases. A value here is not a 1999 value unless a dated period source is cited.** Unknown values are `null`.

## takp.json and peq.json

| Field | Meaning |
| --- | --- |
| `points[].id`, `group` | Source IDs. `takp:` numbers are real spawn2 IDs and `takp:g` numbers real group IDs. `peq:` numbers are spawn2 IDs, but `peq:p` groups are invented per point because the export dropped group IDs |
| `server`, `loc` | Server X, Y, Z, and the same numbers in `/loc` order Y, X, Z |
| `heading` | Value with its `unitsPerTurn`: 256 for TAKP, 512 for ProjectEQ. A few stored values exceed one turn and are kept |
| `respawnSeconds`, `varianceSeconds` | Variance is a total width. The emulator rolls from half below to half above |
| `rawWeight`, `sharePct` | The stored weight, and its share of the group's total. Share is `null` when hour windows change the total |
| `zeroWeight` | Entry can never be rolled and appears only by script |
| `weightSum` | The emulator rolls against the eligible total, so a total other than 100 is **not** a chance of no spawn. No dataset field here records a no-spawn chance |
| `hours` | Game hours, inclusive, when the entry is eligible |
| `spawnLimit`, `pool` | Maximum living members of the group. Below the point count, the points form a linked pool |
| `era` | Expansion range and content flags. `classicEligible` is false when gated later. Flags are read by name: `Classic_OldWorldDrops`, `OldPlane_*` and `May1999` count as classic, `Sept2000` and `June2001` as later. **That reading is inferred.** In `paw` and `southkarana` the flag `OldPlane_Hate_Sky` is read the other way round: entries that need it date from 2000-04-10 and are not classic-eligible. Entries switched off by `Classic_OldWorldDrops` are absent from the launch state but some were added within 1999, see [PERIOD-MAPS.md](PERIOD-MAPS.md) |
| `classicSharePct` | Share after dropping entries that are not classic-eligible |
| `kind`, `kindBasis`, `render` | Merchant, banker, trainer, guard, questNpc, named, animal, mob, pet or invisibleTrigger, and the reason. The kind is inferred from class, race, name and scripts. `render: false` marks trigger bodies |
| `floor` | From the local collision mesh: supporting surface, all surfaces at that place, geometry overhead, and water, lava or air. `supportZ: null` means no surface 10 below to 3 above |
| `landmark` | Nearest entry of `landmarks.json` in range, with its kind and distance. `null` when nothing named is close |
| `nearestExit` | Closest zone line, straight-line distance in units, and the compass direction from that line to the point. It ignores walls and floors |
| `samePlaceInPeq`, `quarmDiffers` | Cross-references within 5 units, and changed era or timer in Quarm |
| `grids[].waypoints[]` | Server X, Y, Z, heading, pause seconds. Heading -1 or a missing value means no set facing |
| `wanderType`, `returnBehavior`, `pauseType` | How the emulator walks the list. `null` in ProjectEQ, which did not export it |

A spawn point, a waypoint and a player sighting are separate things. Sightings appear only under `evidence`.

## rares.json

| Class | Rule |
| --- | --- |
| `fixed` | Only occupant of its point |
| `stationaryPlaceholder` | Shares a point that does not move |
| `roamingPlaceholder` | Shares a point with a route or roam box. The placeholder is whichever mob that point spawned, not its species |
| `linkedPool` | One slot, or a few, across several points |
| `zeroWeight` | Present in the group, never rolled |

- `chancePerEligibleRollPct` applies when a qualifying point or pool rolls. It uses only classic-eligible entries when the named is classic-eligible (`rollBasis`). `chanceByHour` replaces it when hours matter.
- `chancePerRandomKillPct` multiplies that by the pool's share of all living spawns. It assumes a full zone and an evenly random victim.
- `advancedBy`, `replacementPlacement`, `coexistence` and `testPlan` are generated from the emulator rules for each class.
- `clockRules` lists the zone conditions that switch the point, with the hours that set them. A change that crosses the threshold can remove the living mob and force a roll without any kill. Setting a value that already holds does nothing. In `takp.json`, `onChange` is the raw code: 0 nothing, 1 remove, 2 remove and reroll, 3 remove and reroll if the timer has run out.
- `evidence.periodRoster` says whether EQ Atlas lists the name, with the page's text date. About 30 of the pages show only a 2020 edit by the current maintainer. Those have `textDate: null` and never raise a status. `evidence.modernWiki` holds 2026 locations and percentages.
- `status` is `emulator data only`, `partly corroborated`, `corroborated` or `disputed`. "Partly corroborated" can mean the name alone.
- A listed rare can be a false positive: article-named creatures sharing four points or fewer are included as candidates (`candidateBasis`).

## Save state

A faithful cycle needs the living member per group, its type and variant, point, grid, waypoint and direction, position and health, remaining timers, active conditions, script counters and random state.

## Rebuilding

`node tools/build-zones.cjs <workdir> <zone>` rebuilds a zone from parsed dumps. `tools/parse-dump.cjs` makes those from the SQL files. `node tools/validate.cjs` checks everything and needs no work folder. The work folder is temporary and is not kept in the project.

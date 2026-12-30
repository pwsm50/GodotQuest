# Zone populations

Every classic zone in the research list except the Arena, which has no spawns, is filled from [the zone research](../research/zone-populations/README.md): 10,924 spawn points with their timers, weights, hours, routes and factions. Greater Faydark keeps its own [data and rules](gfaydark-population.md). Kunark, Velious, Luclin and Planes of Power are filled by the same tools: see [later zones](later-zones.md).

**This is a reconstruction.** Weights, timers, chances and routes come from the TAKP emulator database of November 2026. No 1999 source for them was found. Two things differ from the database:

- **Levels.** 422 creature types whose database level lies outside what players saw in game from November 1999 to January 2000 use the seen level and hit points. This is the only period evidence in the data ([list](../research/zone-populations/npc-levels-2000-01.json)). The database's numbers stay beside them under `db` as level, highest level, hit points and highest hit. Their damage is scaled to the new level, which is an estimate.
- **Quillmane.** His share of the South Karana pool is set to 11%. That rests on player logs from 2018 to 2026, not on a 1999 source, as [his dossier](../research/zone-populations/zones/southkarana/quillmane.md) explains.

The state is March 2000, just before Kunark, which Paul chose for the whole game. The planes, the Temple of Solusek Ro and the quest creatures of late 1999 are in. The `flags` line of the rules file holds this choice. The research files mark the state at launch instead.

**Splitpaw is the rebuilt one.** Its date is disputed: search extracts give 10 April 2000, but newsgroup posts discuss "the new Paw" from 1 January 2000 ([loot tables](loot-tables.md#era)). The dated posts won. The old gnolls and their shamans roam South Karana, and one is in Quillmane's pool. No date was found for Kerra Isle, so it has the database's only version.

## Where the parts are

| Part | File |
| --- | --- |
| Data per zone | `Scripts/Game/Content/Populations/` |
| Builder, and the judgements the data cannot make | `tools/build-populations.cjs`, `tools/population-rules.json` |
| Reading the data, the game clock | `Scripts/Game/Content/ZonePopulation.cs` |
| Timers, rolls, pools, events, walking | `Scripts/Game/Content/ContentRuntime.Population.cs` |
| Checks | `Scripts/Diagnostics/PopulationChecks.cs` |

Ids stay fixed because saves use them: a spawn is `<zone>_spawn_<TAKP spawn2 id>`, a creature its TAKP npc_types id (from 90,000,000 on the spawn comes [from ProjectEQ](later-zones.md#gaps-in-kunark)), and a scripted arrival `<zone>_event_<rule>_<place>`. New event rules must go at the end of a zone's list.

## Rules

- **Roll.** When a point's timer ends, it picks one creature by weight among those allowed at that hour. Some entries are empty and restart the timer.
- **Timer.** The listed time, plus or minus half the listed variance.
- **Pools.** A pool with a limit has several points and only that many creatures. A death starts one timer, then a random free point of the pool rolls. Quillmane works this way.
- **Clock.** A Norrath day is 72 real minutes and follows the computer's clock, so it also passes while the game is closed. `/time` shows it. Night and day creatures replace each other at their hours unless they are fighting.
- **Walking.** All ten route types of the database, with their pauses. On a route that picks its next point at random, everyone starts toward a random point, not the first one, so a crowd that shares a route spreads over it. Creatures without a route may roam a box. Walkers far from the player move in half-second steps, and roamers there stand still.
- **Attack on sight.** Follows the player's standing with the creature's [faction](factions.md). Guards leave peaceful creatures alone and fight those their faction hates.
- **City people.** Hand-written characters take over the researched spot of the same name and keep their dialogs, quests and services. Guild masters and merchants stay on their spot.
- **Saves** keep the creature, level, place and timer of every point. A save from before this change starts these zones fresh; the character is not touched.

## Water

Code: `ContentRuntime.Heights.cs`, for the game and the server alike.

- **Swimming.** In liquid deeper than about 70% of its height a creature swims. It keeps to the line between its route points, under the surface and above the bed. Where that line leaves the water, as between the hills around Dagnor's Cauldron, it swims just under the surface and walks on where the ground begins.
- **Animation.** Swimmers use the swimming clip, and tread water when they stop. Fish keep their own idle. Skeletons, snakes and others whose EverQuest model has no such clip walk instead.
- **Fish** (piranhas, sharks, sailfins, seahorses, swordfish, mermaids, kedge) turn back where the water ends, also in a chase. The sirens of the Ocean of Tears sit on their island because EverQuest puts them there.
- **Chases.** Everyone else climbs out after the player and swims home afterwards.
- **Routes through rock.** Many round trips close with a straight line through solid rock. A creature on such a route turns back at its end. Where a route picks its next point at random, it picks one with ground on the way. Someone whose own place has no way to the route begins on it. Gaps of under 4 m are crossed.
- **Steep roofs** count as ground for whoever stands on them, as in the Plane of Hate.
- **Changed on purpose.** `types` and `groups` in `population-rules.json` replace values of a creature or a spawn group. So far only [Terrorantula](terrorantula.md), who stands alone at his old place.
- **Places outside the map.** One that never walks and has no ground within 60 m does not come up. The check lists these as "left out". A place with an obvious correction gets a `move` rule in `population-rules.json`, with `estimate` when no source confirms it: so far A Guardian of the Arx in Sanctus Seru (352280), whose listed height is under the city, and the six under [later zones](later-zones.md#changed-on-purpose). Left out: a bandit in East Karana (329564), one of the places of the Lower Guk basilisk (11449460), and those in [later zones](later-zones.md#known-gaps). Our own quest animals wander near the closest researched creature when their made-up place has no ground.
- **Saves.** A creature that an older save left in the air comes down when the zone loads.

`CAMP_CHECK_HEIGHTS=zone,zone` with `--self-test` looks for creatures in the air and fish on land: every spawn point, every route and twenty minutes of walking. It needs converted zones but loads no pictures. `CAMP_CHECK_FEEL_ONLY=swimmers` with `--zone` checks animation and a chase, and takes pictures with a display.

## Treetops

Roamers have an area instead of a point and come up at a random place in it. The height map shows the highest surface there, which in a forest is the solid roof of leaves. `WorldSession.OpenGround` (`WorldSession.Ground.cs`) gives the ground instead, for the server and a private world alike.

- **What counts as ground.** Triangles of the collision mesh that share corners form a piece. The land is one or a few pieces at least 200 m wide. Trees, houses and rocks are pieces of their own, the widest crown 160 m. EverQuest's invisible box around each zone is left out. A detailed piece between 100 and 200 m can be a hill, so nobody comes up there. This is worked out on another thread while the zone loads, in open country only.
- **Up high on purpose.** Whoever has a listed height keeps it: lookouts on towers, the people of Kelethin.
- **Walking.** Nobody on a random stroll steps onto something 3 m above the ground and above all heights listed for them. Creatures on EverQuest's own routes follow them, and now and then cross a rock or a bridge.
- **Saves.** Whoever an older save left on a treetop goes back to where it comes up.

`CAMP_CHECK_HEIGHTS` counts creatures "on treetops or roofs", says how much of the roaming area lies under something, and puts creatures on treetops to see them come down. `CAMP_CHECK_ONLINE_ONLY=treetops` looks at Feerrott and Toxxulia Forest with two players on a server, and needs both zones.

## Under the ground

Water regions go on under the land, the invisible box around a zone has a bottom, and a straight line between two route points leads through a hill. So creatures walked and swam where nobody could see them. On December 29, 2026 the check found about 60 in the Twilight Sea, 45 in the Swamp of No Hope and some 30 elsewhere.

- **The rule.** `WorldSession.GroundOver` gives the ground above a place that lies under it. The next surface overhead decides: under the ground one sees the back of a floor, while a cave or a room has a ceiling. Loose rocks, trees and houses have no inner side and do not count. In open country only the box's broad, flat bottom counts as "no floor", because floors under other floors can be real.
- **Walking and swimming.** `HeightAt` puts a creature on that ground, and a fish turns back. Where a line cuts through a mountain and there is nothing to stand on, it keeps to the line and is not lifted more than 25 m. A roamer turns back before it slips into a bridge or a hill.
- **Zones whose land hangs together badly** (Twilight Sea, Cobalt Scar, Eastern Wastes, Stonebrunt): there every upper side counts, because `OpenGround` knows less than three quarters of the land.
- **Saves.** Whoever an older save left under the ground goes back to where it comes up (`HasLeftRange`), in every zone.

`CAMP_CHECK_HEIGHTS` reports them as "below the ground". Checked with 88 real zones: all of Velious, Luclin and Planes of Power that have creatures, and 17 of classic and Kunark. The code is the same in the others, but they were not run.

## Scripted arrivals

`events` in the rules file. A death can bring something else, at the body or at fixed places, at once or after a delay. A set can return together, like the Upper Guk crocodiles. A living guard can call its companions back.

- **Plane of Sky:** the last azarack brings the Protector of Sky. Noble Dojorn brings the Overseer of Air, who brings the Hand of Veeshan. Bees split until Bzzzt brings Bazzt Zzzt. Carriers and harvesters split. The first death on the Keeper of Souls' island, of any carrier, harvester or tamer, brings him exactly 20 minutes later. That is Paul's choice after a guide that says 80 minutes. The time also passes while nobody is there. He leaves 48 minutes later unless somebody fights him, and no death calls him again until 4 hours after the one that did. In a private copy he and Bazzt Zzzt never leave, because those who could call them again may all be dead. The spirocs call each other back. Sirran appears after each island's boss for 20 minutes. The one on the sixth island calls the Sister of the Spire when he hears [the right words](raid-bosses.md#conversations).
- **Plane of Fear:** Cazic Thule's return refills the plane.
- **Others:** Varsoon, Rathyl, Kizdean Gix, Zixx Nenix, Broon, Zahal the Vile, Shaman Lenrel and Shaman Ren`Rex, Terrorantula, minotaur slavers, Queen Klicnik and more.

## Not in the game

- 1,652 points of later expansions or patches, 48 boats and 184 invisible helpers are left out on purpose.
- Gkzzallk and Hollish Tnoops come through [their quests](quests.md).
- 13 merchants have no stock. See [merchants](merchants.md#known-gaps).

## Rebuilding and checking

```
node tools/build-populations.cjs <dump folder> [zone or expansion number...]
```

The dump folder holds the TAKP tables as JSON and is not in the repository. `CAMP_CHECK_POPULATION=zone,zone` with `--self-test` checks loaded zones: ground under every creature, no wall around it, models, pool limits, twenty minutes of walking, the timer after a kill, events and saving.

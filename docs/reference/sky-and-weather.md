# Time, weather and zone moods

## Clock

`GameClock` (`Scripts/Game/Content/GameClock.cs`) is the only place to read the time. A day lasts 72 minutes, as in EverQuest. It follows the computer's clock. `Ahead` shifts it, which is how a server or debug mode sets it.

- `Describe()` gives "8:45 PM", `Hour` 0 to 23, `TimeOfDay` hours with fractions.
- Spawns that depend on the hour use the same clock.

## Weather

`Weather.At(zone)` computes rain or snow from the clock and the zone's name. Computers with the same clock agree without sending anything. Only `Weather.Force` and `Weather.Release` change it, and a server only has to send those.

It follows the emulator: every 200 of Norrath's minutes a dry zone throws one of its four chances. Rain or snow then lasts the listed hours, and a pause as long follows. That makes some zones wet: Qeynos and Everfrost have weather over 40% of the time, Unrest half of it.

`Weather.Wet(zone)` is how much rain lies on the ground, computed the same way. A storm fills the puddles in about 3 minutes, and full ones dry in about 8. Light rain fills them more slowly and only partly. Snow leaves none.

Now and then a [great storm](storms.md) comes on top of it: a blizzard, a thunderstorm or a dust storm.

## Moods

`ZoneMood` holds a zone's kind, sky, fog, fixed hour, brightness and weather chances.

- **Source:** `ZoneSkies.json`, from the TAKP database of 2026-11-18, a later rebuild of early EverQuest. Rebuild it with `node tools/build-skies.cjs <dump.sql>`.
- **By hand**, in `ZoneMood.Change`: Paul asked for a red sky and night in the Plane of Fear, a darker Greater and Lesser Faydark and night in Unrest. The two Faydarks have clear air and an open sky, dimmed on a curve (`NoonDim`): half of the light is gone at midday, less in the morning and evening, nothing at night. Claude added night in Mistmoore, and darker light in Nektulos, Kithicor, Toxxulia and Feerrott.
- **City of Mist:** Paul wants it very dark and gloomy. It is always night, with about 40% of the light of another city's night (`Light`, and `DarkNight` 1, which lets a darker light count in full at night). The mist is as thick as in the thickest swamp and grayer than EverQuest's green, which would paint the walls. It gets ordinary rain but no great storm, because lightning would brighten it. Lamps, carried lights and eyes that see in the dark make a clear difference.
- **Temple of Cazic-Thule:** Paul wants dark skies, so it is always night. The bright teal "sky" over the green orb of the Avatar of Fear was the pool above that room, seen from below. Water shines with the light of the hour, so the night darkens it too.
- **Red rain:** Paul asked for it in the Plane of Fear (`RainColor`). EverQuest's data lets it rain there for a minute at most, so Claude gave it 6 to 12 minutes at a time, about a fifth of the time.
- **Indoor zones** have no sun, sky or weather. They get a dim light in the color of their fog. Indoor cities are brighter.
- **Nights** are dark but playable without a torch. A zone with darker light loses less of it at night.
- **Estimates:** EverQuest's table of hourly light was found only as a picture, so the curve of the day (`SkyLook`) is an estimate. Fog keeps EverQuest's colors and the order of thin and thick air, but shows much farther than the original.

## Drawing

`ZoneSky` reads the three above and draws them. It never changes them.

- The sky gradient lights the zone, so it is only redrawn when a color changes visibly. Clouds, sun, moon and stars (`heavens.gdshaderinc`) are drawn with it in `zone_sky.gdshader`, but get their values from global uniforms (`sky_...`), because a changed uniform of its own would light the zone anew. They must not go on a sheet before the sky: hot air, water and ice show a copy of the screen that is taken before anything see-through is drawn. Only a zone seen through a wormhole has such a sheet (`sky_dome.gdshader`), because the global values belong to the zone on screen. `CAMP_CHECK_FEEL_ONLY=skybehind` checks it.
- The moon is a made-up picture, `Textures/moon.png`, drawn by `python3 tools/build-moon.py`. It is about 7 degrees wide (`0.060` in `heavens.gdshaderinc`), far larger than the real one, and does not show in zones with a closed sky, such as Unrest, Mistmoore, Everfrost and the Plane of Fear.
- Rain and snow are one mesh around the camera (`falling.gdshader`). `RoofMap` knows the highest solid surface everywhere, so it stays dry in houses and caves. Many open zones have an invisible ceiling in their solid surfaces, which would keep all rain off. Anything more than 3 meters above the highest visible point of the map is therefore not a roof. Drops are drawn after water (`RenderPriority` 3), or the calm water along the shores hides them, and end at its surface (`RoofMap.Waters`). They go by [daylight](daylight.md) instead, so they also fall under trees and stay out of enclosed places. The wet ground still goes by `RoofMap`, so it gets no puddles under the crowns of Kithicor.
- Wet ground (`WetGround`, `wet_ground.gdshader`) is a thin skin over everything opaque that looks up. It is made at the first rain and hidden while the zone is dry. Flat places get puddles with rings where drops hit, and slopes get thin streams that run downhill, faster where it is steep. The map of roofs keeps it dry in houses, and the surfaces of water are added to that map so that no lake bed gets puddles. Paul wants the water subtle: clear, only slightly darker than the dry ground, with a faint sky in it, and bright only where the sun or moon glints into the eye. Hills and houses in the map of heights block the glint. In Fear the water is a thin red film without a glint. Puddles take about a quarter of flat ground in full rain (`0.575` in the shader). The skin is lit by hand from `SkyLook`, because Godot's own light made it cost 2 to 3.5 ms. Its shader and that of the drops are prepared while the zone loads: compiled at the first rain, they stopped the game for 0.3 seconds.
- Paul wants the water on the ground subtle and clear, visible mainly by its glints. The sky is mirrored only faintly, at most 6%, and not beyond 30 m, because more than that looks like cut-outs laid on the ground. Six small waves break the sun into sparks. Waves smaller than a few pixels only dim and widen the glint, which keeps far puddles from shimmering. While it rains `WetGround` turns the sun off for the water.
- Shaders that color themselves (water, smoke, splashes) read `zone_light`, `zone_fog` and `zone_haze`, or they would glow at night.
- The benchmark is always early afternoon and dry.
- Rain and thunder use `rainloop`, `thunder1` and `thunder2` from the EverQuest installation, when it has them.

## Dark treetops

Paul wants thick, heavy, dark fog at the tops of giant trees, so that they seem to block out the sun almost completely. `ZoneMood.Canopy` says from which height over the ground it begins, from which one it hides everything, and how much sun is left below.

| Zones | Crowns | Begins | Closed |
|---|---|---|---|
| Toxxulia, Kithicor, Feerrott | 95 to 135 m | 34 m | 74 m |
| Nektulos | 20 to 70 m | 24 m | 54 m |

- `ZoneSky.Canopy.cs` draws it with `canopy.gdshader`, one sheet over the screen that is drawn before all that is see-through. Names, fires and spells in front of it stay clear.
- Greater and Lesser Faydark had it until December 30, 2026. Paul found the fog there too much.
- It follows the ground. `LowGround` takes the lowest visible surface in every 16 m and smooths it. The solid surfaces are no use for that: Toxxulia has an invisible floor 60 m below the ground.
- Its color is a dark, grayer shade of the zone's fog, so it follows the hour, the weather and eyes that see in the dark. Far away the lighter air below the crowns lies before it.
- Every player's own game draws it. A server is not involved.
- `CAMP_CHECK_SKY_CANOPY=1` with `CAMP_CHECK_SKY_ONLY=tox` takes pictures at the starting place, with and without it. A place such as `0:200` instead of 1 goes there, and `-274:157:40` looks for the floor from 40 m down, as on Kelethin.
- Open: its cost was not measured on a graphics card.

Hot air over fires and torches bends a copy of the screen that the dark air is not in, so `heat.gdshader` lays it over that itself, from the same `canopy.gdshaderinc`. Any new shader that reads the screen and can be seen against the treetops must do the same.

## Try it

In debug mode: `/time 9 pm`, `/weather rain 3`, `/weather snow`, `/weather storm`, `/weather clear`, `/weather auto`. Setting the hour also moves the spawns that depend on it.

`CAMP_CHECK_SKY_ONLY=1` with `--self-test` checks the rules. Zone codes instead of 1, such as `unrest,gfaydark`, also take pictures. `CAMP_CHECK_SKY_HOURS=13,0` picks the hours. The pictures show an open place, the sky, a place under a roof in the rain, puddles and streams by day and night, a shore and the edge of a roof in the rain, water from above and below, and the moon. `CAMP_CHECK_SKY_TIMING=1` with `CAMP_CHECK_OFFSCREEN=full` prints the GPU time of clouds, heavy rain and wet ground instead, looking ahead and down. Start Godot with `--disable-vsync` for it, or an idle graphics card slows its clock and the times grow. The check also prints the longest frame as the first rain falls. `CAMP_CHECK_SKY_RAIN=1` makes it rain in the benchmark.

`CAMP_CHECK_SKY_PLACES=6` with a zone code takes pictures of the arrival and five spots far apart instead, the last also with each kind of eyes and a lightstone. It prints the places. Give that list instead of the number to compare a change at the same places, `x:y:z:turn:tilt` for a view of your own. `CAMP_CHECK_ONLINE_ONLY=sight` with `--zone citymist` checks that a zone keeps its own hour on a server.

## Eyes in the dark

| Sight | Who |
|---|---|
| None | Humans, barbarians, erudites |
| Infravision, slightly red | Dwarves, gnomes, half elves, halflings, high elves, iksar, ogres, trolls, Vah Shir, wood elves |
| Ultravision, slightly purple | Dark elves |

- Spells and items give sight through effect 65 (infravision) and 66 (ultravision). An illusion lends the eyes of its race. The best one counts (`CharacterState.NightSight`), and the character window names it.
- `SkyLook.For` changes the light, the fog and the light of shaders that color themselves. The darker the zone, the more it helps, in dungeons too. In full daylight nothing changes. The night itself is as bright as before, so everyone can still play in it.
- The sight of race, worn items and lasting spells already counts at character select and in a zone seen through a wormhole (`WorldSession.SeeAs`), so nothing changes on entering. New code that shows a zone before its game runs calls it too. A new character is shown with the sight of the race alone.
- Only the player at this computer sees it. Fires go by the hour and not by the eyes.
- Who has which sight comes from the EverQuest Legends wiki and Allakhazam. How much brighter each one is, is an estimate.
- `CAMP_CHECK_FEEL_ONLY=looks` checks it and takes the same picture with each kind of eyes. `CAMP_CHECK_SELECT_ONLY=sight`, `CAMP_CHECK_ONLINE_ONLY=sight` and `CAMP_CHECK_WORMHOLE=sight:commons` watch every frame of entering the world, also on a server, and of changing zones.

## Shadows

The sun and the moon share one light with shadows (`EnvironmentBuilder`). Its `ShadowBias` of 0.1 and `ShadowNormalBias` of 4 keep flat ground from shading itself in stripes. Down to 0.04 and 1.2 the stripes come back, most of all under a low sun or moon. From 0.2 on, shadows start to come off the feet. Compare on Vulkan: the OpenGL fallback hides most of the stripes. Only the player's own computer draws shadows, so a server is not involved.

# Waves

Large waters rise and fall. It is only a picture: swimming, breath, boarding, steering and everything the server knows use the calm surface that EverQuest painted.

## What decides their height

- **The size of the water.** What counts is how far its widest open place is from the nearest shore. Up to 25 m there are no waves, from 450 m on they are as high as they get: `WaveMap.SizeOf`. Lake Rathetear gets 0.65 of 1, East Freeport's harbor 0.47, the Ocean of Tears 1.
- **The place.** They run out toward shores, piers, rocks and shallow water, so they never wash through anything solid.
- **The weather.** They follow the mean of the zone's [wind](wind.md) over the last minute. The highest crests on the open sea are about 0.6 m in clear weather, 1.2 m in steady rain and 2 m in a storm. On lakes the long waves shrink the most, which leaves a short chop.

## How it works

- `WaveMap` is made for each zone while it loads, from the painted water and the solid ground: a grid of 4 m cells with the size of the waves and the height of the calm water. A new zone needs nothing.
- `SeaWaves` holds eight waves, from 74 m down to 3.7 m long, that run about where the wind blows. `Shaders/waves.gdshaderinc` has the same sums. Change both together.
- **No grid.** Straight waves of a few lengths cross in a pattern that repeats everywhere. So each wave has two slow partners: `Bend` curves its crests by up to `Bow` (the same number as `WAVE_BOW`), and `Group` lets it swell and die away, along its crests too. The fine ripples lie in three layers at different angles, so that their repeats never line up.
- **Whitecaps.** Where the crests of several waves meet, the water breaks: `wave_shape` adds the waves up (`WAVE_CAPS`), and `water.gdshader` draws torn foam there and a thinning net behind it, where the crest was a moment ago. A few show on the ocean in clear weather, more in rain and most in a storm, fewer on smaller waters and none at the shore. Shore foam is separate and unchanged. Whitecaps are drawn only, and need no messages: they follow from the waves, which are the same for everybody.
- `Sea` lays a fine sheet around the camera, 640 m wide to each side, which `water.gdshader` moves (`WAVE_SHEET`). The painted water leaves out what the sheet covers. Beyond it the water is flat and only shaded like waves.
- Whoever floats is drawn higher or lower by as much as the wave below them: `PlayerController.RideWaves`, `ContentWorldRenderer.RideWaves` and `Ferries.Afloat`. `WaveRide` makes the change between water, deck and land smooth.
- **Rule for new code:** ask `ZoneRegions` for anything that matters to the game, and use `Sea` only to draw. Whatever asks whether the eye or the ear is under water uses `WorldSession.LooksUnderWater`. Whatever is drawn at the surface adds `Sea.LiftAt`.

## Online

Everything follows from the clock that the server hands to every game and from the weather, so all players see the same wave in the same place. Nothing is sent, and the server does nothing. Each game may turn waves off for itself without any effect on the others.

## Limits

- Ships with a deck close to the water, such as the Barrel Barge, are lifted a little by crests that would wash over it.
- Under [ships](boats.md) the sea may rise and fall by more than the ship does, because long hulls hardly move.
- The cost on a real graphics card has not been measured yet.

## Checks

- `CAMP_CHECK_FEEL_ONLY=waves` with `--zone oot`, `lakerathe` or `freporte`: heights, distance to solid things, a swimmer, the eye, small boats. With a display it takes pictures; `CAMP_CHECK_WAVES=storm` limits them to one weather, and `wide` to two views over open water. Run it without `--fixed-fps`, because the waves follow the real clock.
- `CAMP_CHECK_ONLINE_ONLY=waves`: two players in the Ocean of Tears on one server.

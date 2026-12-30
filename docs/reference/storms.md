# Great storms

Paul wants blizzards in snowy zones, rainstorms with huge streaks of lightning elsewhere, and huge dust storms in deserts. Each hides part of the land, but nobody should be unable to see at all. After seeing the first ones Paul wanted to see "a lot more" in all three, so they are two and a half times as clear now.

## Which zone gets what

`ZoneMood.Storm` decides, from the weather and the kind of each zone.

- **Dust:** both Ro deserts, Oasis, Scarlet Desert, Marus Seru, Mons Letalis, Maiden's Eye.
- **Blizzard:** Everfrost, Halas, Cobalt Scar, Dreadlands, Eastern and Western Wastes, Great Divide, Iceclad.
- **Thunderstorm:** every other open zone where EverQuest lets it rain, and Ocean of Tears, the Arena, Dawnshroud, Twilight Sea, Stonebrunt, Tenebrous Mountains, Umbral Plains, Timorous Deep and the Plane of Storms.
- **None:** dungeons and indoor cities, and planes and islands in the sky without weather.
- **Chosen by Claude, not confirmed:** dust on Luclin's gray plains, blizzards in the Dreadlands and Cobalt Scar, thunder in zones with both rain and snow, red rain with lightning in the Plane of Fear.

## When

- `Weather.StormOf` throws once for every 24 minutes of play: 45% bring a storm of 5 to 9 minutes. That is about one an hour in each zone. It takes 75 seconds to build up and as long to fade. Light rain and snow come as before.
- Everything follows from the clock and the zone's name, as [the rest of the weather](sky-and-weather.md) does, so all players on a server have the same storm and nothing is sent. A spell that clears the sky ends it for everyone (`Msg.RainEnds`).
- `WeatherNow.Rage` is its strength from 0 to 1. Wind goes up to its strongest, and with it [trees](wind.md) and [waves](waves.md).

## Lightning

`Lightning.Last` says which bolt strikes, where and how long ago, from the clock alone. One comes in each square of 1400 m, so everybody has one near. There are about 7 a minute, and **never two within 3 seconds**, because quick flashes can trigger fits. The flash of each rises and fades softly once. Thunder comes later the farther away it struck. Heavy rain outside a storm has only a glow in the clouds.

It is a picture and hurts nobody.

## What one still sees

| | At 25 m | At 60 m | At 200 m |
|---|---|---|---|
| Blizzard | 84% | 66% | 25% |
| Dust storm | 84% | 66% | 26% |
| Thunderstorm | 88% | 74% | 37% |

The share of a thing's own colors that is left in the fog. Gusts take some more for a moment, and thin in between. Names, bars, the target ring and spells are drawn after the gusts and stay clear. What creatures notice and how far spells reach does not change.

## Inside

Paul wants no storm in buildings and tunnels, but still the whole storm under a canopy that is open at the sides. How enclosed a place is comes from [daylight](daylight.md), for storms and for ordinary rain and snow:

- Deep in a house or a tunnel the air is as clear as in dry weather, nothing falls or blows, lightning hardly lights it up, and rain and wind are quiet. It changes over a few meters at the entrance.
- Whoever is inside still sees the storm through a window, a door or the mouth of the tunnel: `storm_air.gdshader` puts back out there the fog that is missing (`outside`).
- Under trees and open canopies it storms as outside. A solid canopy still keeps straight rain off, but not flying snow and dust.
- In code: `ZoneSky.Reach(place)`, in shaders `weather_in(place)` from `weather_in.gdshaderinc`.

Under water there is no storm.

## Drawing

- `SkyLook` thickens and colors the fog. At night the air is about as bright as the ground, or snow and sand would look like soot.
- `ZoneSky.Storm.cs` moves the drops, the gusts, the bolts, the flash and the thunder.
- `storm_air.gdshader` draws gusts and snow or sand running over the ground, one sheet over the screen before everything see-through. Its noise is a room (`RoomNoise`), not a picture: a flat picture folds over in the round steps of the ray, which made the sky look like the inside of a tunnel. It never looks behind what ends the ray, or the storm over a hill would show on the walls of a tunnel in it. Hot air copies the screen without it, so `heat.gdshader` hides itself by `storm_rage`.
- Both shaders are prepared while a zone with storms loads, so that nothing stops when the first one comes.

## Settings

In Options, Graphics. The first two are matters of taste, and no preset changes them.

- **Storms:** 100% to 0%. At 0% rain and snow still fall, but the air stays as clear as in usual rain, and there is no dust.
- **Lightning Flashes:** at 0% the sky and the land don't light up, and bolts come slowly and faintly.
- **Storm Detail:** Low has no gusts and Medium has simpler ones. The air is equally thick in all three, so nobody sees farther with it.

## Try it

- In debug mode, in the private world: `/weather storm` starts the zone's own, `/weather blizzard`, `/weather thunderstorm` and `/weather dust` any. `/weather auto` goes back.
- On a server nobody can start one. The server's command `weather` says when the next one comes.
- `CAMP_CHECK_SKY_ONLY=1` checks the rules, and `CAMP_CHECK_SKY_STORM=1` with zone codes also what is drawn, with pictures. `=film` with `--fixed-fps 15` saves every frame to `BenchmarkResults/film-<zone>`, `=up` and `=up-clear` do the same looking straight up, in the storm and in dry weather, `=scout` prints places for `CAMP_CHECK_SKY_PLACE=x:z:degrees`. With `CAMP_CHECK_SKY_HEIGHT` a film can start in a tunnel, through the player's eyes. In North Ro one begins at `-577:462` and height 0.3.
- `CAMP_CHECK_ONLINE_ONLY=storms`: two players and a server in one thunderstorm.

Open: its cost was not measured on a graphics card, and it was not seen in every zone.

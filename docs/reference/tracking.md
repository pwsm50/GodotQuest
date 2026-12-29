# Tracking and the maps

## Who tracks

| Class | Highest skill | Reached at level | Reach per point | At level 1 | Farthest |
| --- | --- | --- | --- | --- | --- |
| Ranger | 200 | 39 | 12 units | 37 m | 732 m |
| Druid | 125 | 24 | 10 units | 30 m | 381 m |
| Bard | 100 | 19 | 7 units | 21 m | 213 m |

**Paul's choice (2026-12-27): all three track from level 1, and only the highest skill differs.** Until then the skill can reach 5 per level + 5. `TrackingRules.Highest` and `Cap` set this. The highest values match the TAKP table in `Scripts/Game/Content/SkillCaps.json`, a later reconstruction of the Mac server. That table starts Druids at 20 and Bards at 35, and those rows are not used. Do not let an import bring them back.

The reach comes from the [EverQuest Legends wiki](https://eqlwiki.com/Skill_Tracking) and the EQMacEmu source. The wiki calls the Bard's 7 units a guess.

Our own choices: a character without the skill gets it at the cap of their level, so tracking is useful at once. Following a trail trains the skill, at most every 8 seconds. The list shows guards and merchants too, as in EverQuest.

## What the skill opens

| Tracking skill | Opens |
| --- | --- |
| 25 | Search the list by name |
| 60 | Sort by name, level or distance, both ways |
| 100 | Show only some kinds: beasts, foes, undead, folk |

A first guess, set in `TrackingRules`. Paul wants everything open by 100, so that Bards get it too. The filters narrow the list, not the dots on the maps. They last until the player leaves the zone.

Within 10 m of the followed creature, height included, the trail ends by itself. Tracking goes on.

## Waypoints

Everyone has one waypoint, with or without Tracking.

- **Set:** right-click the full map, then "Set Waypoint". Or click the label or mark of a zone line, which leads to that line.
- **Clear:** right-click the waypoint, on the full map or the mini map, or its zone label. A second click on the label clears it too.
- **End:** it goes when the player comes within 4 m, height included, or leaves the zone. One at a zone line stays until the line is crossed.
- **With tracking:** the newest choice leads. Setting a waypoint lets go of a followed creature. Following a creature after that keeps the waypoint, and the wisp turns back to it once the creature is found, lost or let go.
- **Floors:** the waypoint stands on the floor that the map shows: the highest under the open sky, the player's own under a roof. When no way leads up there, the wisp leads to another floor at that spot, such as the room under a roof. The wisp does not know lifts, so from the ground a platform of Kelethin leads to the spot below it.
- **Online:** the waypoint is only in the player's own game. The server and other players know nothing of it. It comes back after a lost connection, but not after logging out.

`Waypoint` holds it, `GameplaySession.Tracking.cs` has the rules, and `ZoneMapView.PlaceAt` turns a click into a place. `GuideFinder` looks for a way near the two ends first and then in the whole zone. It is not the creatures' path finder ([pathfinding](pathfinding.md)).

## Tombstones

A tombstone marks where each of your own corpses lies in the zone, on the full map and the mini map. It moves when the corpse is dragged, and goes when nothing is left on the corpse, whoever took the last of it, or when the corpse decays. A corpse with nothing on it never has one, even while it can still be resurrected.

Online, only the owner sees it. The corpses are kept with the character, so the tombstone is there again after logging in.

`Tombstones` holds the places, `GameplaySession.Tracking.cs` fills them from `Graves`, and `ZoneMapView` draws them.

## Your target

The creature you have targeted has a red ring with four ticks on the full map and the mini map, for every class, with or without Tracking and also while tracking is turned off. It moves with the creature and goes when the target dies, is let go of or is off that part of the map. Without Tracking nothing else is told: no list entry, name or trail.

Other players are never marked, so that nobody can follow an enemy on the map.

Online, each player's game marks its own target from the creature positions it already has. Nothing is sent.

`GameplaySession.Target` is the target, and `ZoneMapView.TakeAim` places the mark on every frame.

## The windows

- The footprints on the mini map and above the list turn tracking off and on: dots, ring, line, trail and the dot on the compass. The Track ability turns it on again.
- "Hide map" leaves only the tracking list, a window with a place and a size of its own. Only those who can track have it. Without the skill the whole map comes back.
- The mini map zooms from 0.25x (1200 m across) to 8x, the full map from 1x (the whole zone) to 8x. The steps are in `MapChrome`. Zoom changes only what is drawn. The dots come from the `Tracker`, so they never reach beyond the tracking range.
- A creature's dot is 4 pixels wide at the furthest step and 15 at the closest, outline included, in real pixels at any UI Scale (`ZoneMapView.SizeDots`). The pointer finds a dot from 12 pixels away. The rings of the target and the followed creature, the player's arrow, tombstones and waypoints keep their size.
- The compass (`CompassBar`) is for every class. It moves and resizes like the other parts of the screen. The dot is the followed creature, with an arrow at the end when it is behind the player.
- What was chosen is kept in `floating-panels.cfg`, beside the places of the windows.

## How it works

- `Scripts/Game/Tracking` has the rules and the `Tracker`, which looks around four times a second for one character and keeps plain data. The maps and the trail only read it.
- `ZoneMap` draws each zone from its own geometry on another thread while the zone loads, with up to four floors on top of each other. Under the open sky the maps show the highest surface everywhere. Under a roof they show the floor nearest to the player. `OpenSky` decides which, from the highest solid thing `ZoneMap` drew over the player and around them. It does not use the rain's `RoofMap`, because there tree crowns count as roofs. Zones without a sky always show one floor. North is up: in the world that is -X, and east is -Z. Convert with `ZoneMap.Flat`.
- `GuideFinder` searches a way over those floors on another thread. `GuideTrail` weaves the light along it and searches again only when the creature moved 4 m or the player left the way.
- Debug mode, "Raise or lower skills", sets a skill up to the most the class ever reaches, at any level. The character's own values are kept beside it and come back with Reset. Switching debug mode off keeps the new ones.

- `ZoneMap.Smooth.cs` makes the soft picture of outdoor zones: `Settle` tells hills from buildings where the name of a picture does not, removes water under land and a lid over a whole zone, and `Soften` blurs colors, heights and shapes by the size of the zone's own triangles. The shader draws buildings sharp on top. Zones without a sky do not use it.
- `MapPad` takes the pointer on the full map: 5 pixels of movement make a drag, anything less is a click. Overlapping dots list their names, and the nearest one takes the click.

## Checks

- `CAMP_CHECK_MAP_ONLY=rules` with `-- --self-test` checks the rules without a world. A list of zones, such as `gfaydark,soldungb`, saves pictures of their maps, and `zone@height` shows another floor.
- `CAMP_CHECK_FEEL_ONLY=map` plays a Ranger, `mapplain` a Warrior, `mapwaypoint` sets and clears waypoints, `maptombstone` dies and loots the corpse, `maptarget` targets creatures as a Warrior and `maptargetranger` as a Ranger, and `maptime` measures. `CAMP_CHECK_ONLINE_ONLY=waypoint`, `tombstone` and `maptarget` do the same on a server. Add `--zone code` for another zone.

Measured 2026-12-27 in Greater Faydark at 3440 x 1440, with 272 of 382 creatures in reach: 14.3 to 15.0 ms a frame without tracking and 13.5 to 14.1 ms with it, which is noise. The tracker's own work is 0.005 ms a frame. The graphics card needs about 0.6 ms more for the trail and 1 to 2 ms more for the full map with everything on it.

## Ways to other zones

Both maps mark every way to another zone, and the full map names it (`ZoneMap.FindExits`).

- **Zone lines** come from the volumes. The floors show where people walk in. A line that no floor touches, because it is thin or stands on a sill like the portal to the Plane of Fear, is placed by its volume (`ZoneRegions.LineVolumes`).
- **Books, stones and other teleporters** come from the doors, and **spires** from `ZoneLines.json`. They show once their expansion is open.
- Ways to the same zone within 48 m are one. Teleporters within a zone and the void below the Plane of Sky have no mark. Ships move and have none either.
- Names never lie on each other. A mark without room for its name shows it under the pointer.
- `CAMP_CHECK_MAP_ONLY=ways` with `--self-test` compares the maps with the zone line research, the doors and the spires. `ways:feerrott,nexus` takes only these zones and `ways:2/4` the second quarter. Zones have to be prepared.

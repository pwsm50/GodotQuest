# How the bars are drawn

Escape → Graphics → Bars. The choice belongs to each player's own game, also online. The server knows nothing about it.

| Look | What it is |
| --- | --- |
| Polished glass | Rounded and glossy, with a bright edge where the fill ends. |
| Gold frame (default) | Pointed gold frames with violet gems. Bars under 9 pixels, as in the raid window, only get a gold rim. |
| Living liquid | Slowly swirling liquid in a glass tube, with one long, low swell at its edge. |
| Carved stone | Stone with studded ends and a mark at every fifth. |
| Slim and slanted | Thin slanted bars with the texts beside them. A bar too short for that keeps them on it. |
| Plain | Flat color, as before the looks existed. |

In every look but Plain, lost health stays pale for 0.4 seconds and drains in another 0.6, and health under a quarter pulses.

## How it works

- `Scripts/UI/Gauge.cs` is the one bar of the whole interface: own, target, group, raid, pet and extended target frames, casting, breath, experience, advancement, songs, loading and setup.
- `Shaders/bar.gdshader`, with the drawing in `bar.gdshaderinc`, draws it from distances, so it is sharp at any size and needs no pictures. The order of the looks there is that of `GaugeLook`.

## Below the names of creatures

Every creature that can be fought has a thin health bar below the name over its head, and a mana bar under that if it has mana. There are no numbers. `Scripts/World/NameBars.cs` sets them up, and `Shaders/name_bar.gdshader` draws them in the same looks. Both shaders share `bar.gdshaderinc`. They hide with the names, beyond 90 m.

On a server the mana comes with the health (`CreatureVitals.Mana`).

## Rules for new code

- A new bar is a `Gauge`, or `UiKit.Progress` and `UiKit.Bar` in a container. Set `MaxValue` and `Value`. Never draw a bar with a `ProgressBar` or `ColorRect`, it would not follow the setting.
- Give texts to `Gauge.Write` instead of laying labels over the bar, because the slim look puts them beside it. `Reserve` takes the widest texts, so that the bar keeps its length while the numbers change.
- When a bar changes to another creature, call `Forget` first, or the difference looks like a loss. `PlayerFrame.ShowUnit` does it when `who` changes.
- A window that is only a frame around a bar leaves it out while `Gauge.Framed` is true, as the experience bar does.

Check: `CAMP_CHECK_BARS_ONLY=1` with `--self-test`. With a display it takes pictures of every look.

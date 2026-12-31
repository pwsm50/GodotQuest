# Releases

The hosted server and its players only get a new version when the host makes a release: in the [control panel](control-panel.md), on the page **Releases**, with **Make a release**. GitHub's `main` runs ahead of it. Nobody else updates the first server.

## What the button does

1. It takes the newest commit of `main` and builds everything from that one, in a folder of its own.
2. It makes the players' [setup file](packaging.md), starts the new game once without a window, and asks the [common login](login-server.md) for an answer with it.
3. It builds the server and sends it to the machine, where nothing happens yet.
4. It waits until nobody plays. The page says who does, and **Warn them and go on** sends them a countdown instead.
5. The server makes a backup, restarts with the new version, and goes back to the one before if it does not open within 90 seconds. The login on the same machine follows, so for some seconds nobody can log in. Whoever plays on another server goes on.
6. Only now the setup file goes into `dist` in the project's folder, with `What is new.txt`.
7. It also goes to the private storage at Amazon, from where the players' download link takes it. If only that fails, the release stands, and **Put it behind the link** tries again.
8. A finished post for Discord goes to the clipboard, always [laid out alike](setup-download.md#version-numbers-and-the-post) and at most the 2,000 characters that Discord takes. The page shows it too, with **Copy the post**.

If a step fails or is called off, the server and the files in `dist` stay as they were. The panel's window may be closed meanwhile, but the computer has to stay on.

The text of what is new is what [the changelog](../../CHANGELOG.md) has gained since the version that the server ran. Lines about the panel, scripts and hosting are left out. **A change that players notice needs a line there, in words that they understand.**

It takes 4 GB of free space for some minutes. The last two setup files stay (70 MB each), and one unpacked game (320 MB, see below).

## Version numbers

The first release is `beta-v1.0.0`. For each release the panel offers the next number for small changes (`beta-v1.0.1`), for much that is new (`beta-v1.1.0`), and the full release, which starts over at `v1.0.0` and is newer than every beta. Another number can be typed in, but it has to be newer than the last one. A release that fails or is called off uses up no number.

The number is in the setup's name, on the login page, in the message about an old version, on the download page and in the panel. The panel writes it into `project.godot` (`config/version`) of the copy that it builds, and `GameVersion.cs` reads it. The project's own game says **Development version**.

## Playing while main is ahead

`play.cmd` compares the version for online play (`Wire.Protocol`) of the project with that of the last release.

| Start | Game |
| --- | --- |
| `play.cmd`, both the same | The project's own, the latest |
| `play.cmd`, not the same | The released one, exactly what the players have |
| `play.cmd -Private` | Always the project's own. **This Computer** is only there |

The released game lies unpacked in `%LOCALAPPDATA%\CampCheck\released`, beside `releases.json`. The panel puts it there. So a release has to be made on the computer that plays. Without one, or after a new version came to the server in another way, `play.cmd` starts the project's own game, and that says so when the two do not fit.

Both share characters of the private world, settings, window places, the remembered login and the prepared files:

- The older one leaves in the files what it does not know, see [settings](settings.md#two-versions-at-once).
- Only the project's game has the private world, so the older one never opens those characters.
- A zone whose prepared form has changed between the two (`CacheFormat.Version`, `JoinedZones.Version`, `OutdoorZones.GroundVersion`) is prepared again after each switch. That takes seconds, up to a minute for the largest.

## Players with an old version

A game that is too old for the server says so in the list of servers (**Update needed**, with where to get the new one), when they press Play, and when the server is updated while they play. It is only refused when `Wire.Protocol` differs. Otherwise an older setup can still join.

## The [download link](setup-download.md)

The panel puts two files into the private bucket: `setups/<setup file>` first, then `setups/latest.json`, which names it. Whoever reads `latest.json` therefore always finds a whole setup. Its fields are `setup`, `size`, `sha256`, `version` (the number), `build`, `protocol`, `made` (UTC), `needed` (whether older setups can no longer join) and `news`. Only releases for the first server go there.

For the post the panel takes the address from `eq-files/download-address.txt` on the host's computer (from `tools/hosting/download/setup.sh address`). It is a secret, so it is in neither the repository nor the setup. After `setup.sh new-address` that file needs the new one. Without the file, the post has no address.

The panel's key may write under `setups/`, not read or delete. The link itself, its daily limit and the removal of old setups are not the panel's.

## For development

- Push to `main` as before. Raising `Wire.Protocol` locks nobody out any more, because the server stays as it is until the release.
- A release brings only the game. What lies in `tools/hosting` for the machine (service, firewall, `eq-control`) comes with `server.sh deploy`, which refuses the first server unless the host asked for it. If a change needs both, tell the host before the release.
- The login of an older release has to understand the newest game and the other way round for the moment between the two steps. Raise `LoginServer.Version` only with a plan for that.
- `dotnet run --project tools/CampCheck.Panel -- --project . --godot <Godot> --try-build <new folder>` does everything of a release that happens on this computer, and sends nothing. Delete the folder afterwards.
- Code: `Builder.cs`, `Shelf.cs` and `MakeRelease` in `Desk.cs` of the panel, `tools/package.ps1`, `run.ps1`, `update` in `eq-control.py`.

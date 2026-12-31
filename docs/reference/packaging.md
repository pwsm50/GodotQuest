# The setup file and the first launch

For the players of the hosted server the [control panel makes it](releases.md), together with the server's update. `package.cmd` makes one by hand from the project folder, for trying it out or for a server of your own: `dist/by-hand/CampCheck-Setup-<date>.exe`.

It has the game, the server and the tools that read EverQuest's files. It needs no .NET, Godot or Git on the other computer, installs for one Windows user, and has none of EverQuest's files. [Host a server](../hosting.md) has the steps for hosts and players.

## Making it

- `tools/package.ps1` downloads Godot's export templates and NSIS once, with fixed checksums, exports the game with `export_presets.cfg`, publishes the two tools, and runs `tools/setup/setup.nsi`.
- With `-Login`, `-Day`, `-Commit` and `-Output` it works in a folder without Git, as for a release.
- It stops when it finds an EverQuest file type in the result.
- It needs `eq-files/login.json` in the project, the place of the [common login](login-server.md), and stops without it.
- Files the game reads at run time must be embedded in `CampCheckGodot.csproj` or be Godot resources. The project folder does not exist in the packaged game.
- `EqTools` starts the extractor and the converter: from `tools` beside the packaged game, otherwise from their build folders.
- Licences are in `licenses`. The quest scripts are GPLv3, so their text goes along as `quest-scripts.zip`.

## What only the project has

The private world, servers by address (**Another Server**), the checks and the benchmark belong to the game from the project folder. They are for development (Paul, 2026-12-30). `Scripts/App/ProjectCopy.cs` is a constant: true in the project's Debug build, false in an exported one, so the way there is not in the players' game at all.

- In the project, the login page shows **This Computer** and **Another Server** only after `play.cmd -Private` (`--private`).
- A player's game always begins with the common login and connects to no server that the login did not offer. It refuses `--private`, `--skip-menu`, `--self-test`, `--visual-test` and the benchmark.
- It can still run a server (**Host a server**). Players reach that one only when the login lists it.
- New ways into a world without the login go behind `ProjectCopy.Is`.

## Host a server

`tools/setup/host.ps1` is the one script for hosts. The installed game starts it with `host/Host a server.cmd`, and the project with `server.cmd`.

- Its answers go into `server.json`. `host.json` beside it says that the questions were asked and for which version the zones were prepared.
- It reads the exit code of the server: 0 ends, 10 asks the questions again (`setup`), 11 leaves the rest to a running setup file, anything else starts the server again after ten seconds, unless it ran for less than a minute.
- `setup.nsi` ends a running server with the file `stop-for-update` in the server's folder, and starts it again afterward.
- Backups and staying awake are in `Scripts/Net/GameServer.Upkeep.cs`.

## The first launch

`SetupPage` asks for a folder, and if wanted a second one, before the login page, when there are no prepared files or the chosen folder is gone. `AssetFolder.Look` decides what it is:

| In the folder, or directly below it | What happens |
| --- | --- |
| `manifest.json` (or `eq-assets/manifest.json`) | Used as it is |
| `global_chr.s3d`, in up to two folders | `EqSetup` prepares it: extractor, icons, loading art, class art, spell effects. The result goes to the usual `eq-assets` (see below), or to `eq-assets-<id>` when that already holds something else |

- An interrupted preparation goes on where it stopped, when the same folder is picked.
- Two folders can be anywhere and come in either order. A choice of both is written with a semicolon between them, also in `assets.json`. `EqObjectModels.Folders` takes it apart.
- The choice is in `assets.json` in the save folder. `run.ps1` reads it too. `--assets` and `CAMPCHECK_EQ_ASSETS` go before it.
- Files from another folder get a zone cache of their own, `godot-cache-<id>`.
- Sounds, music and doors come from the installations themselves (`EqObjectModels.SoundFolders` and `Installations`): first those in the chosen folder, then those in the manifest.
- **Game Files** in the menu shows the same window. Another folder restarts the game.
- `--prepare "<dir>;<dir>"` does it without a window, and `--prepare-only gfaydark,global` only a few archives.

### Where the files are

`Shared/EqPlace.cs` decides. `run.ps1`, `tools/setup/host.ps1` and `tools/eq-assets.cjs` repeat its rule.

- The installed game uses `%APPDATA%\CampCheck\eq-assets`, with the converted zones beside it in `godot-cache`.
- A game that runs from the project uses `eq-files\eq-assets` and `eq-files\godot-cache` in the project folder. If that has no `eq-assets` and `%APPDATA%\CampCheck` does, it goes on with the ones there. So an older project copy needs no move, and a test copy reads the files of the main project.
- Converted zones and saved bodies name pictures by full path. `EqPlace.Moved` finds those again after `eq-assets` has moved.
- On Paul's computer both folders in `%APPDATA%\CampCheck` are links (junctions) to `eq-files` since 2026-12-29, for the installed game. To take one away without its files, use `cmd /c rmdir "%APPDATA%\CampCheck\eq-assets"` without `/s`. Never delete a link with `Remove-Item -Recurse` or `rmdir /s`. The uninstaller leaves `%APPDATA%\CampCheck` alone.
- Git, Godot's importer (`.gdignore`), the build and the export all leave `eq-files` out. `git clean -x` would delete it: never run that in a project with files in it.

## The list of files

`Scripts/Game/Content/AssetList.gz` has the name, size and checksum of every file on a computer where all of it works, and nothing of the files themselves. **Check Every File** compares the chosen folder with it and writes `file-check.txt`.

- `--asset-list <file>` writes a new list. Do that after the prepared files change on purpose.
- `--asset-check <dir>` compares without a window.
- A different patch of EverQuest shows as different files, which is not an error by itself. Files that the first launch prepared (`setup-log.txt` is there) can differ in their bytes, so only their zones are compared.

## Checks

`CAMP_CHECK_FOLDER_ONLY=1` with `--self-test`.

To try the server of an installed game without a question from the Windows firewall, set `CAMP_CHECK_LOCAL_SERVER=1`. Then only this computer reaches it.

`CAMP_CHECK_FIRST_LAUNCH=<folder with prepared files>` plays the first launch in an installed game and ends with 0 when the login page came up. Set `APPDATA` and `CAMPCHECK_EQ_ASSETS` to empty folders with it, so that nobody's settings are touched.

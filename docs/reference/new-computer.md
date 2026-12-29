# Set up another computer

`new-computer.cmd` makes another Windows computer play from this project, like the first one: `play.cmd` gets the newest version from GitHub each time. For somebody who should not need GitHub, make a [setup file](packaging.md) instead.

1. Copy `new-computer.cmd` to the other computer. This one file is enough.
2. Double-click it. If Windows warns about it, press **More info → Run anyway**. Allow the installations that it asks about.
3. Sign in to GitHub in the window that opens. The project is private.
4. In the game's **Game Files** window, choose EverQuest Legends as the first folder and Project Quarm as the second. Reading them takes from ten minutes to an hour, once, and about 12 GB.
5. After that, start the game with **EverQuest** on the desktop.

It installs Git and the .NET 10 SDK with winget, and puts Godot into `%LOCALAPPDATA%\Programs\Godot`, where `run.ps1` finds it. The project goes to `C:\Projects\GodotQuest`. What is already there is left alone, so it can be run again after a failure.

`-Folder` changes the place of the project. `-Desktop` and `-NoStart` are for trying the script.

Characters and worlds of the private world stay on their computer. Characters on a server are the same from every computer.

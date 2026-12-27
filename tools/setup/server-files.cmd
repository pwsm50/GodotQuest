@echo off
title EverQuest server files
cd /d "%~dp0.."
echo Preparing the zones for the server. The first time takes about ten minutes.
rem The server on this computer reads them from here. For another computer, copy the folder "world" to the same place there.
EverQuest.console.exe --headless -- --server-files "%APPDATA%\Godot\app_userdata\Camp Check\server" %*
echo.
pause

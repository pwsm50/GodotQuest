@echo off
title EverQuest server
cd /d "%~dp0.."
EverQuest.console.exe --headless -- --server %*
echo.
pause

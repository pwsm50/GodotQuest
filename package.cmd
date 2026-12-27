@echo off
rem Makes the one setup file for players in the folder "dist". docs/reference/packaging.md
call "%~dp0play.cmd" package
if errorlevel 1 exit /b 1
start "" "%~dp0dist"

@echo off
rem Makes a setup file out of this folder, for trying it out or for a server of your own. docs/reference/packaging.md
rem For the players of the hosted server use "Make a release" in the control panel, so that server and setup fit together.
call "%~dp0play.cmd" package
if errorlevel 1 exit /b 1
start "" "%~dp0dist\by-hand"

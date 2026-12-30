@echo off
rem The control panel of the hosted server. docs/reference/control-panel.md
setlocal
cd /d "%~dp0"
call "%~dp0run.cmd" panel %*
if errorlevel 1 pause

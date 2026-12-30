@echo off
title CampCheck server
cd /d "%~dp0.."
rem One line, because an update replaces this file while it runs.
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0host.ps1" %* & exit /b

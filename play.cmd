@echo off
setlocal
cd /d "%~dp0"

where git >nul 2>nul
if errorlevel 1 (
  echo.
  echo ERROR: Git was not found on PATH. Install Git for Windows first.
  pause
  exit /b 1
)

for /f "delims=" %%b in ('git rev-parse --abbrev-ref HEAD') do set "BRANCH=%%b"
if /i not "%BRANCH%"=="main" (
  echo.
  echo ERROR: This repository is on branch "%BRANCH%", not "main".
  echo Run "git checkout main" in this folder, then start play.cmd again.
  pause
  exit /b 1
)

echo.
echo == Getting the latest code from GitHub ^(main^)
call git pull --ff-only origin main
if errorlevel 1 (
  echo.
  echo ERROR: Could not update from GitHub.
  echo Check your internet connection and local changes with "git status".
  echo Fix the problem, then start play.cmd again.
  pause
  exit /b 1
)

echo.
set "MODE="
if /i "%~1"=="game" set "MODE=1"
if /i "%~1"=="benchmark" set "MODE=1"
if /i "%~1"=="selftest" set "MODE=1"
if /i "%~1"=="bake" set "MODE=1"
if /i "%~1"=="all" set "MODE=1"
if /i "%~1"=="asset-audit" set "MODE=1"
if /i "%~1"=="package" set "MODE=1"
if defined MODE (
  echo == Starting: run.cmd %*
  call "%~dp0run.cmd" %*
) else (
  echo == Starting the game
  call "%~dp0run.cmd" game %*
)
set "RC=%ERRORLEVEL%"
if not "%RC%"=="0" (
  echo.
  echo The game stopped with exit code %RC%. Read the messages above.
  pause
)
exit /b %RC%

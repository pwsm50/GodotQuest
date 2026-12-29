@echo off
rem Sets up another Windows computer to play from this project: installs Git, the .NET 10 SDK and Godot where they are missing,
rem gets the project from GitHub, puts "EverQuest" on the desktop and starts the game. This one file is enough. It can be run
rem again at any time and only does what is missing. docs/reference/new-computer.md
setlocal
set "SELF=%~f0"
powershell.exe -NoLogo -NoProfile -ExecutionPolicy Bypass -Command "& ([scriptblock]::Create(([IO.File]::ReadAllText($env:SELF) -split '(?m)^#POWERSHELL\s*$', 2)[1]))" %*
set "RC=%ERRORLEVEL%"
echo.
if not "%RC%"=="0" echo Setup stopped. Read the message above, then run this file again.
if not "%RC%"=="0" pause
exit /b %RC%
#POWERSHELL
param(
    [string]$Folder = "C:\Projects\GodotQuest",
    [string]$Repository = "https://github.com/pwsm50/GodotQuest.git",
    # Where the shortcut goes, for a try.
    [string]$Desktop = [Environment]::GetFolderPath("Desktop"),
    [switch]$NoStart
)
$ErrorActionPreference = "Stop"
$ProgressPreference = "SilentlyContinue"

function Step([string]$text) { Write-Host ""; Write-Host "== $text" -ForegroundColor Cyan }
function Fail([string]$text) { Write-Host ""; Write-Host "ERROR: $text" -ForegroundColor Red; exit 1 }
function Has([string]$name) { [bool](Get-Command $name -CommandType Application -ErrorAction SilentlyContinue) }
# A program that was just installed is on the PATH of new windows only.
function Update-Path {
    $new = @([Environment]::GetEnvironmentVariable("Path", "Machine"), [Environment]::GetEnvironmentVariable("Path", "User")) -join ";"
    $env:Path = (("$env:Path;$new" -split ";") | Where-Object { $_ } | Select-Object -Unique) -join ";"
}
function Install([string]$id, [string]$what, [string]$page) {
    if (-not (Has "winget")) { Start-Process $page; Fail "$what is missing and Windows' own installer (winget) is not here. Install $what from the page that just opened, then run this file again." }
    Step "Installing $what (Windows may ask for permission)"
    & winget install --id $id --exact --source winget --silent --accept-package-agreements --accept-source-agreements
    Update-Path
}
function Has-Sdk {
    if (-not (Has "dotnet")) { return $false }
    [bool]((& dotnet --list-sdks) -match '^10\.')
}

try {
    if (-not [Environment]::Is64BitOperatingSystem) { Fail "The game needs 64-bit Windows." }

    if (-not (Has "git")) { Install "Git.Git" "Git" "https://git-scm.com/download/win" }
    if (-not (Has "git")) { Fail "Git could not be installed. Get it from https://git-scm.com/download/win and run this file again." }
    if (-not (Has-Sdk)) { Install "Microsoft.DotNet.SDK.10" "the .NET 10 SDK" "https://dotnet.microsoft.com/download/dotnet/10.0" }
    if (-not (Has-Sdk)) { Fail "The .NET 10 SDK could not be installed. Get it from https://dotnet.microsoft.com/download/dotnet/10.0 and run this file again." }

    # run.ps1 looks in this folder by itself.
    $godot = Join-Path $env:LOCALAPPDATA "Programs\Godot"
    $name = "Godot_v4.8-stable_mono_win64"
    $console = Join-Path $godot "$name\${name}_console.exe"
    if (-not (Test-Path -LiteralPath $console)) {
        Step "Getting Godot 4.8 (100 MB)"
        New-Item -ItemType Directory -Force -Path $godot | Out-Null
        $zip = Join-Path $godot "download.zip"
        try {
            [Net.ServicePointManager]::SecurityProtocol = [Net.ServicePointManager]::SecurityProtocol -bor [Net.SecurityProtocolType]::Tls12
            Invoke-WebRequest -UseBasicParsing -Uri "https://github.com/godotengine/godot-builds/releases/download/4.8-stable/$name.zip" -OutFile $zip
            if ((Get-FileHash -LiteralPath $zip -Algorithm SHA256).Hash -ne "B541D52F0DA14D4E568D1BEA2A60F3D3D35FD3598D9CCF18C831BA5B276DADF6") { Fail "The Godot download is damaged. Run this file again." }
            Expand-Archive -LiteralPath $zip -DestinationPath $godot -Force
        } finally { Remove-Item -LiteralPath $zip -Force -ErrorAction SilentlyContinue }
        if (-not (Test-Path -LiteralPath $console)) { Fail "Godot was not found in its own download." }
    }

    if (Test-Path -LiteralPath (Join-Path $Folder ".git")) { Write-Host "The project is already in $Folder." }
    else {
        if ((Test-Path -LiteralPath $Folder) -and (Get-ChildItem -LiteralPath $Folder -Force | Select-Object -First 1)) { Fail "$Folder exists and holds something else. Move it away, then run this file again." }
        Step "Getting the game from GitHub into $Folder"
        Write-Host "The project is private. If a window asks you to sign in to GitHub, use the account that the project belongs to."
        New-Item -ItemType Directory -Force -Path (Split-Path -Parent $Folder) | Out-Null
        & git clone --branch main $Repository $Folder
        if ($LASTEXITCODE -ne 0) { Fail "The project could not be downloaded. Check the internet connection and the GitHub sign-in." }
    }

    if ($Desktop) {
        $link = (New-Object -ComObject WScript.Shell).CreateShortcut((Join-Path $Desktop "EverQuest.lnk"))
        $link.TargetPath = Join-Path $Folder "play.cmd"
        $link.WorkingDirectory = $Folder
        $link.IconLocation = "$(Join-Path $godot "$name\$name.exe"),0"
        $link.Save()
    }
    Write-Host ""
    Write-Host "Ready. From now on, start the game with EverQuest on the desktop. It gets the newest version each time." -ForegroundColor Green
    if ($NoStart) { exit 0 }

    Step "Starting the game"
    Write-Host "It asks for its folders once: EverQuest Legends in the first field, Project Quarm in the second."
    & (Join-Path $Folder "play.cmd")
    exit $LASTEXITCODE
} catch { Fail $_.Exception.Message }

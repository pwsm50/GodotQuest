# Builds the one setup file that players run: the game, .NET, and the programs that read their EverQuest installation.
# The control panel starts it for a release, on a copy of what is on GitHub. By hand: package.cmd, or run.cmd package. docs/reference/packaging.md
param(
    [Parameter(Mandatory)] [string]$Godot,
    [string]$Output = "",
    [string]$MakeNsis = "",
    # The place of the common login, when it is not in this folder.
    [string]$Login = "",
    # Date and commit for the name and version of the setup, where this folder has no Git.
    [string]$Day = "",
    [string]$Commit = "",
    [switch]$KeepFolder
)
$ErrorActionPreference = "Stop"
$ProgressPreference = "SilentlyContinue"
$root = Split-Path -Parent $PSScriptRoot
$runtime = "win-x64"
$onWindows = [System.Environment]::OSVersion.Platform -eq "Win32NT"
$data = if ($onWindows) { $env:LOCALAPPDATA } else { Join-Path $HOME ".local/share" }
if (-not $Output) { $Output = Join-Path $root "dist" }

function Step([string]$text) { Write-Host ""; Write-Host "== $text" -ForegroundColor Cyan }
function Check([string]$what) { if ($LASTEXITCODE -ne 0) { throw "$what failed." } }
function Fetch([string]$url, [string]$file) {
    # curl comes with Windows 10 and later, and is many times quicker than Invoke-WebRequest.
    & (Get-Command curl.exe, curl -CommandType Application -ErrorAction SilentlyContinue | Select-Object -First 1).Source -fL --retry 3 -# -o $file $url
    Check "The download of $url"
}

# Players only get in through the common login: their build has no private world and takes no addresses (Scripts/App/ProjectCopy.cs).
if (-not $Login) { $Login = Join-Path $root "eq-files/login.json" }
if (-not (Test-Path -LiteralPath $Login)) { throw "eq-files\login.json is missing. Without it nobody could log in with this setup. docs/reference/login-server.md says what is in it." }

New-Item -ItemType Directory -Force -Path $Output | Out-Null
$stage = Join-Path $Output "files"
if (Test-Path -LiteralPath $stage) { Remove-Item -LiteralPath $stage -Recurse -Force }
New-Item -ItemType Directory -Path $stage | Out-Null

# ---- Godot's parts for Windows, once
$version = "4.8.stable.mono"
$templates = if ($onWindows) { Join-Path $env:APPDATA "Godot\export_templates\$version" } else { Join-Path $data "godot/export_templates/$version" }
if (-not (Test-Path -LiteralPath (Join-Path $templates "windows_release_x86_64.exe"))) {
    Step "Getting Godot's export files (1.2 GB, only once; 100 MB of it stay)"
    New-Item -ItemType Directory -Force -Path $templates | Out-Null
    $tpz = Join-Path $templates "download.zip"
    try {
        Fetch "https://github.com/godotengine/godot-builds/releases/download/4.8-stable/Godot_v4.8-stable_mono_export_templates.tpz" $tpz
        Add-Type -AssemblyName System.IO.Compression.FileSystem
        $zip = [System.IO.Compression.ZipFile]::OpenRead($tpz)
        try {
            # The program itself last, because its presence says that this is done.
            foreach ($name in "version.txt", "windows_release_x86_64_console.exe", "windows_release_x86_64.exe") {
                [System.IO.Compression.ZipFileExtensions]::ExtractToFile($zip.GetEntry("templates/$name"), (Join-Path $templates $name), $true)
            }
        } finally { $zip.Dispose() }
    } finally { Remove-Item -LiteralPath $tpz -Force -ErrorAction SilentlyContinue }
}

# ---- the program that makes the setup file, once
if (-not $MakeNsis -and -not $onWindows) { $MakeNsis = (Get-Command makensis -ErrorAction Stop).Source }
if (-not $MakeNsis) {
    $nsis = Join-Path $data "CampCheck\nsis-3.11"
    $MakeNsis = Join-Path $nsis "makensis.exe"
    if (-not (Test-Path -LiteralPath $MakeNsis)) {
        Step "Getting NSIS, which makes the setup file (2 MB, only once)"
        New-Item -ItemType Directory -Force -Path (Split-Path -Parent $nsis) | Out-Null
        $file = "$nsis.zip"
        Fetch "https://downloads.sourceforge.net/project/nsis/NSIS%203/3.11/nsis-3.11.zip" $file
        if ((Get-FileHash -LiteralPath $file -Algorithm SHA256).Hash -ne "C7D27F780DDB6CFFB4730138CD1591E841F4B7EDB155856901CDF5F214394FA1") { Remove-Item -LiteralPath $file; throw "The NSIS download is not the expected file." }
        Expand-Archive -LiteralPath $file -DestinationPath (Split-Path -Parent $nsis) -Force
        Remove-Item -LiteralPath $file
    }
}

Step "Building the game"
& $Godot --headless --path $root --export-release Windows (Join-Path $stage "CampCheck.exe") | Where-Object { $_ -cmatch "ERROR:|error CS|warning CS" } | ForEach-Object { Write-Host $_ }
Check "The export"
foreach ($file in "CampCheck.exe", "CampCheck.console.exe", "CampCheck.pck", "data_CampCheckGodot_windows_x86_64/CampCheckGodot.dll") {
    if (-not (Test-Path -LiteralPath (Join-Path $stage $file))) { throw "The export made no $file. Run it again, or look at the messages above." }
}

Step "Building the programs that read EverQuest"
foreach ($name in "CampCheck.Converter", "EqExtractor") {
    & dotnet publish (Join-Path $root "tools/$name") -c Release -r $runtime --self-contained -p:DebugType=none -o (Join-Path $stage "tools") --nologo -v:quiet
    Check "The build of $name"
}

Step "Adding the licences and the host's files"
$licenses = Join-Path $stage "licenses"
Copy-Item -LiteralPath (Join-Path $root "tools/setup/licenses") -Destination $licenses -Recurse
Copy-Item -LiteralPath (Join-Path $root ".godot/mono/temp/obj/Quests.zip") -Destination (Join-Path $licenses "quest-scripts.zip")
Add-Type -AssemblyName System.IO.Compression
Add-Type -AssemblyName System.IO.Compression.FileSystem
$zip = [System.IO.Compression.ZipFile]::Open((Join-Path $licenses "quest-scripts.zip"), "Update")
try { if (-not $zip.GetEntry("LICENSE")) { [System.IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip, (Join-Path $root "Quests/LICENSE"), "LICENSE") | Out-Null } } finally { $zip.Dispose() }
New-Item -ItemType Directory -Path (Join-Path $stage "host") | Out-Null
foreach ($file in "Host a server.cmd", "host.ps1") { Copy-Item -LiteralPath (Join-Path $root "tools/setup/$file") -Destination (Join-Path $stage "host") }
Copy-Item -LiteralPath $Login -Destination (Join-Path $stage "login.json")
if (-not $Commit) { $Commit = & git -C $root rev-parse --short HEAD }
if (-not $Day) { $Day = Get-Date -Format "yyyy-MM-dd-HHmm" }
Set-Content -LiteralPath (Join-Path $stage "version.txt") -Value "$Day $Commit" -Encoding ASCII

# Nothing of EverQuest may be in what is handed out, whatever lies around in the project.
$foreign = Get-ChildItem -LiteralPath $stage -Recurse -File | Where-Object { $_.Extension -in ".s3d", ".eqg", ".pfs", ".wld", ".gltf", ".glb", ".dds", ".bmp", ".tga", ".mp3", ".xmi", ".wav" }
if ($foreign) { throw "These files do not belong in the setup: $($foreign.FullName -join ', ')" }

Step "Making the setup file"
$setup = Join-Path $Output "CampCheck-Setup-$Day.exe"
& $MakeNsis -V2 "-DSOURCE=$stage" "-DOUTPUT=$setup" "-DVERSION=$Day" (Join-Path $root "tools/setup/setup.nsi")
Check "The setup file"
if (-not $KeepFolder) { Remove-Item -LiteralPath $stage -Recurse -Force }
# Older ones only fill the disk.
Get-ChildItem -Path (Join-Path $Output "*") -Include "CampCheck-Setup-*.exe", "EverQuest-Setup-*.exe" | Where-Object { $_.FullName -ne $setup } | Remove-Item -Force
Write-Host ""
Write-Host ("Done: {0} ({1:0} MB)" -f $setup, ((Get-Item -LiteralPath $setup).Length / 1MB)) -ForegroundColor Green

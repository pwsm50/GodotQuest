# Builds the one setup file that players run: the game, .NET, and the programs that read their EverQuest installation.
# Started by package.cmd, or: run.cmd package. docs/reference/packaging.md
param(
    [Parameter(Mandatory)] [string]$Godot,
    # Where players find the server, and its password if the host has set one. Asked for when left out.
    [string]$Address,
    [string]$ServerPassword,
    [string]$ServerName,
    [string]$Output = "",
    [string]$MakeNsis = "",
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

# ---- the server that players will find
# The servers that players pick by name, a line for each: address = name. Git leaves this folder out.
$list = Join-Path $root "eq-files\servers.txt"
# With a common login, players log in there and get the list from it. Nothing has to be asked then.
$login = Join-Path $root "eq-files\login.json"
$config = if ($onWindows) { Join-Path $env:APPDATA "CampCheck\server.txt" } else { Join-Path $Output "server.txt" }
if (-not $PSBoundParameters.ContainsKey("Address") -and -not (Test-Path -LiteralPath $login)) {
    $known = @{}
    if (Test-Path -LiteralPath $config) { Get-Content -LiteralPath $config -Encoding UTF8 | ForEach-Object { $a, $b = $_ -split '=', 2; if ($b) { $known[$a.Trim()] = $b.Trim() } } }
    # The first server of the list comes before what was typed in last time.
    $first = if (Test-Path -LiteralPath $list) { Get-Content -LiteralPath $list -Encoding UTF8 | Where-Object { $_ -match '^\s*[^#\s]' } | Select-Object -First 1 }
    if ($first) { $a, $b = $first -split '=', 2; $known['address'] = $a.Trim(); $known['name'] = "$b".Trim() }
    Write-Host "Players find your server without typing anything when you fill this in. Press Enter to keep what is in brackets."
    $Address = Read-Host "Address of your server, such as my-name.duckdns.org [$($known['address'])]"
    if (-not $Address) { $Address = $known['address'] }
    if ($Address) {
        $ServerName = Read-Host "Name of the server [$($known['name'])]"
        if (-not $ServerName) { $ServerName = $known['name'] }
        $ServerPassword = Read-Host "Server password. Only if you have set one; a - removes it [$($known['password'])]"
        if ($ServerPassword -eq "-") { $ServerPassword = "" } elseif (-not $ServerPassword) { $ServerPassword = $known['password'] }
    }
}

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
& $Godot --headless --path $root --export-release Windows (Join-Path $stage "EverQuest.exe") | Where-Object { $_ -match "ERROR|error CS|warning CS" } | ForEach-Object { Write-Host $_ }
Check "The export"
foreach ($file in "EverQuest.exe", "EverQuest.console.exe", "EverQuest.pck", "data_CampCheckGodot_windows_x86_64/CampCheckGodot.dll") {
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
if ($Address) {
    $lines = "address = $Address", "name = $ServerName"
    if ($ServerPassword) { $lines += "password = $ServerPassword" }
    Set-Content -LiteralPath (Join-Path $stage "server.txt") -Value $lines -Encoding UTF8
    # Kept outside the project, so that it can never reach GitHub.
    New-Item -ItemType Directory -Force -Path (Split-Path -Parent $config) | Out-Null
    Set-Content -LiteralPath $config -Value $lines -Encoding UTF8
}
if (Test-Path -LiteralPath $login) { Copy-Item -LiteralPath $login -Destination (Join-Path $stage "login.json") }
elseif (Test-Path -LiteralPath $list) { Copy-Item -LiteralPath $list -Destination (Join-Path $stage "servers.txt") }
$commit = & git -C $root rev-parse --short HEAD
$day = Get-Date -Format "yyyy-MM-dd-HHmm"
Set-Content -LiteralPath (Join-Path $stage "version.txt") -Value "$day $commit" -Encoding ASCII

# Nothing of EverQuest may be in what is handed out, whatever lies around in the project.
$foreign = Get-ChildItem -LiteralPath $stage -Recurse -File | Where-Object { $_.Extension -in ".s3d", ".eqg", ".pfs", ".wld", ".gltf", ".glb", ".dds", ".bmp", ".tga", ".mp3", ".xmi", ".wav" }
if ($foreign) { throw "These files do not belong in the setup: $($foreign.FullName -join ', ')" }

Step "Making the setup file"
$setup = Join-Path $Output "EverQuest-Setup-$day.exe"
& $MakeNsis -V2 "-DSOURCE=$stage" "-DOUTPUT=$setup" "-DVERSION=$day" (Join-Path $root "tools/setup/setup.nsi")
Check "The setup file"
if (-not $KeepFolder) { Remove-Item -LiteralPath $stage -Recurse -Force }
# Older ones only fill the disk.
Get-ChildItem -LiteralPath $Output -Filter "EverQuest-Setup-*.exe" | Where-Object { $_.FullName -ne $setup } | Remove-Item -Force
Write-Host ""
Write-Host ("Done: {0} ({1:0} MB)" -f $setup, ((Get-Item -LiteralPath $setup).Length / 1MB)) -ForegroundColor Green
if ($Address) { Write-Host "It knows your server $Address$(if ($ServerPassword) { " and its password" }), so give it only to people you want there." }

param(
    [Parameter(Position = 0)]
    [ValidateSet("benchmark", "game", "visual", "selftest", "bake", "all", "asset-audit", "server", "server-files", "package", "panel")]
    [string]$Mode = "benchmark",
    [string]$Zone = "gfaydark",
    [string]$Mob = "hum",
    [int]$Mobs = 500,
    [string]$Godot = "",
    [string]$Cache = "",
    [string]$Assets = "",
    [switch]$Rebake,
    [switch]$NoQuit,
    # The login page also offers this computer's private world and servers by address.
    [switch]$Private,
    # Draws on a thread of its own: much faster in large zones, but the game froze with it while it loaded a zone.
    [switch]$DrawThread,
    # Started by Windows after signing in. For the server.
    [switch]$Auto
)

$ErrorActionPreference = "Stop"
$root = $PSScriptRoot
Set-Location -LiteralPath $root

function Fail([string]$Message) {
    Write-Host ""
    Write-Host "ERROR: $Message" -ForegroundColor Red
    exit 1
}

function Write-Step([string]$Message) {
    Write-Host ""
    Write-Host "== $Message" -ForegroundColor Cyan
}

function Resolve-ConsoleVariant([string]$exe) {
    if ($exe -like "*_console.exe") { return $exe }
    $dir = [System.IO.Path]::GetDirectoryName($exe)
    $base = [System.IO.Path]::GetFileNameWithoutExtension($exe)
    $console = Join-Path $dir ($base + "_console.exe")
    if (Test-Path -LiteralPath $console -PathType Leaf) { return $console }
    return $exe
}

function Find-Godot([string]$explicit) {
    $candidates = New-Object System.Collections.Generic.List[string]
    if (-not [string]::IsNullOrWhiteSpace($explicit)) { $candidates.Add($explicit) }
    if (-not [string]::IsNullOrWhiteSpace($env:GODOT)) { $candidates.Add($env:GODOT) }
    $cmd = Get-Command "godot" -ErrorAction SilentlyContinue
    if ($cmd -and $cmd.Source) { $candidates.Add($cmd.Source) }

    $cacheDir = Join-Path $env:LOCALAPPDATA "CampCheck"
    $cacheFile = Join-Path $cacheDir "godot-path.txt"
    if (Test-Path -LiteralPath $cacheFile -PathType Leaf) {
        $saved = (Get-Content -LiteralPath $cacheFile -Raw).Trim()
        if ($saved) { $candidates.Add($saved) }
    }

    foreach ($c in $candidates) {
        if ($c -and (Test-Path -LiteralPath $c -PathType Leaf)) {
            $resolved = (Resolve-Path -LiteralPath $c).Path
            return (Resolve-ConsoleVariant $resolved)
        }
    }

    $roots = @()
    if ($env:USERPROFILE) {
        $roots += (Join-Path $env:USERPROFILE "Downloads")
        $roots += (Join-Path $env:USERPROFILE "Desktop")
    }
    $roots += "C:\Tools"
    $roots += "C:\Godot"
    if ($env:LOCALAPPDATA) { $roots += (Join-Path $env:LOCALAPPDATA "Programs") }
    foreach ($r in $roots) {
        if (-not (Test-Path -LiteralPath $r -PathType Container)) { continue }
        $found = Get-ChildItem -LiteralPath $r -Recurse -Filter "Godot_v4.8*mono*win64*.exe" -ErrorAction SilentlyContinue |
            Sort-Object FullName | Select-Object -First 1
        if ($found) {
            $path = Resolve-ConsoleVariant $found.FullName
            try {
                if (-not (Test-Path -LiteralPath $cacheDir -PathType Container)) {
                    New-Item -ItemType Directory -Path $cacheDir -Force | Out-Null
                }
                Set-Content -LiteralPath $cacheFile -Value $path -Encoding ASCII
            } catch { }
            return $path
        }
    }
    return $null
}

Write-Step "Checking tools"
$dotnetCmd = Get-Command "dotnet" -ErrorAction SilentlyContinue
if (-not $dotnetCmd) {
    Fail ".NET SDK not found. Install the .NET 10 SDK from https://dotnet.microsoft.com/download/dotnet/10.0 or run: winget install --id Microsoft.DotNet.SDK.10 --exact"
}
$sdks = & dotnet --list-sdks 2>$null
if ($LASTEXITCODE -ne 0 -or -not ($sdks | Where-Object { $_ -match '^\s*10\.' })) {
    Fail "The .NET 10 SDK is required (found: $($sdks -join '; ')). Install it from https://dotnet.microsoft.com/download/dotnet/10.0 or run: winget install --id Microsoft.DotNet.SDK.10 --exact"
}

$godotExe = Find-Godot $Godot
if (-not $godotExe) {
    Fail "Godot 4.8 .NET was not found. Download Godot_v4.8-stable_mono_win64.zip from https://godotengine.org/download/archive/4.8-stable/ , unzip it, then run: .\run.cmd -Godot 'C:\path\to\Godot_v4.8-stable_mono_win64.exe'"
}
Write-Host "Godot: $godotExe"

if ($Mode -eq "package") {
    # Apart from the releases of the control panel, which lie in "dist" itself.
    & (Join-Path $root "tools\package.ps1") -Godot $godotExe -Output (Join-Path $root "dist\by-hand")
    exit 0
}

if ($Mode -eq "panel") {
    Write-Step "Opening the control panel"
    & dotnet run --project (Join-Path $root "tools\CampCheck.Panel") -c Release -v q -- --project $root --godot $godotExe
    exit $LASTEXITCODE
}

# The hosted server changes only with a release, and the project may be ahead of it. When the two no longer understand each other, the game of
# the last release is started, as the other players have it. With -Private it is always the project's own. docs/reference/releases.md
$released = $null
if ($Mode -eq "game" -and -not $Private) {
    try {
        $shelf = Join-Path $env:LOCALAPPDATA "CampCheck\released"
        $last = @(Get-Content -LiteralPath (Join-Path $shelf "releases.json") -Raw -Encoding UTF8 -ErrorAction Stop | ConvertFrom-Json | ForEach-Object { $_ })[0]
        $own = [int][regex]::Match((Get-Content -LiteralPath (Join-Path $root "Scripts\Net\Wire.cs") -Raw), "int Protocol = (\d+)").Groups[1].Value
        $exe = Join-Path $shelf "$($last.Version)\CampCheck.exe"
        if ($last.Protocol -ne $own -and (Test-Path -LiteralPath $exe -PathType Leaf)) { $released = $exe }
    } catch { }
}

$convProj = Join-Path $root "tools\CampCheck.Converter\CampCheck.Converter.csproj"
$gameProj = Join-Path $root "CampCheckGodot.csproj"
if (-not (Test-Path -LiteralPath $convProj -PathType Leaf)) {
    Fail "Converter project not found at $convProj. Pull the latest main branch first."
}

# The server needs the converter too, to prepare its zones.
if (-not $released) {
    Write-Step "Building converter (Release)"
    & dotnet build $convProj -c Release --nologo -v:minimal
    if ($LASTEXITCODE -ne 0) { Fail "Converter build failed." }
}
if ($Mode -eq "server") {
    & dotnet build (Join-Path $root "tools\EqExtractor") -c Release --nologo -v:minimal
    if ($LASTEXITCODE -ne 0) { Fail "Extractor build failed." }
}

if (-not $released) {
    Write-Step "Building Godot project (Debug)"
    & dotnet build $gameProj -c Debug --nologo -v:minimal
    if ($LASTEXITCODE -ne 0) { Fail "Godot C# build failed." }
}

if ($Mode -eq "server") {
    Write-Step "Starting the server. Type stop in this window to end it."
    & (Join-Path $root "tools\setup\host.ps1") -Program $godotExe -Project $root -Version (& git -C $root rev-parse --short HEAD) -Auto:$Auto
    exit $LASTEXITCODE
}

if ($Mode -eq "server-files") {
    Write-Step "Gathering the zones for the server"
    $target = Join-Path $env:APPDATA "CampCheck\server-files"
    $a = @("--headless", "--path", $root, "--", "--server-files", $target)
    if (-not [string]::IsNullOrWhiteSpace($Assets)) { $a += @("--assets", $Assets) }
    if (-not [string]::IsNullOrWhiteSpace($Cache)) { $a += @("--cache", $Cache) }
    & $godotExe @a
    if ($LASTEXITCODE -ne 0) { Fail "The zones could not be gathered." }
    Start-Process explorer.exe -ArgumentList "`"$target`""
    exit 0
}

# The same rule as Shared/EqPlace.cs: in the project, or in %APPDATA% where the project has none and that one has.
$eqHome = Join-Path $root "eq-files"
$eqShared = Join-Path $env:APPDATA "CampCheck"
if (-not (Test-Path -LiteralPath (Join-Path $eqHome "eq-assets")) -and (Test-Path -LiteralPath (Join-Path $eqShared "eq-assets"))) { $eqHome = $eqShared }

# The folder that was picked in the game under "Game Files".
$chosen = $null
$choiceFile = Join-Path $env:APPDATA "Godot\app_userdata\Camp Check\assets.json"
if ([string]::IsNullOrWhiteSpace($Assets) -and [string]::IsNullOrWhiteSpace($env:CAMPCHECK_EQ_ASSETS) -and (Test-Path -LiteralPath $choiceFile -PathType Leaf)) {
    try { $chosen = Get-Content -LiteralPath $choiceFile -Raw -Encoding UTF8 | ConvertFrom-Json } catch { Write-Host "WARNING: $choiceFile cannot be read." -ForegroundColor Yellow }
}
if ($chosen -and $chosen.Assets) {
    $Assets = $chosen.Assets
    if ([string]::IsNullOrWhiteSpace($Cache) -and $chosen.Cache) { $Cache = $chosen.Cache }
}
if ([string]::IsNullOrWhiteSpace($Assets)) {
    if (-not [string]::IsNullOrWhiteSpace($env:CAMPCHECK_EQ_ASSETS)) { $Assets = $env:CAMPCHECK_EQ_ASSETS }
    else { $Assets = Join-Path $eqHome "eq-assets" }
}
if ([string]::IsNullOrWhiteSpace($Cache)) {
    if (-not [string]::IsNullOrWhiteSpace($env:CAMPCHECK_GODOT_CACHE)) { $Cache = $env:CAMPCHECK_GODOT_CACHE }
    else { $Cache = Join-Path $eqHome "godot-cache" }
}
$Assets = [System.IO.Path]::GetFullPath($Assets)
$Cache = [System.IO.Path]::GetFullPath($Cache)

if ($released) {
    Write-Step "Starting the released game, $($last.Number)"
    Write-Host "The server still runs this version. The latest one is there with: play.cmd -Private"
    $a = @("--")
    if (Test-Path -LiteralPath (Join-Path $Assets "manifest.json") -PathType Leaf) { $a += @("--assets", $Assets, "--cache", $Cache) }
    # A program with a window of its own does not keep PowerShell waiting by itself.
    $game = Start-Process -FilePath $released -ArgumentList ($a | ForEach-Object { if ($_ -match "\s") { "`"$_`"" } else { $_ } }) -PassThru -Wait
    if ($game.ExitCode -ne 0) { Fail "Game exited with code $($game.ExitCode)" }
    exit 0
}

# Nothing is ready on this computer yet. The game asks for the folder and gets it ready itself.
if ($Mode -eq "game" -and (-not (Test-Path -LiteralPath (Join-Path $Assets "manifest.json") -PathType Leaf) -or (Test-Path -LiteralPath (Join-Path $Assets "setup-unfinished.txt") -PathType Leaf))) {
    Write-Step "Building the tool that reads EverQuest's files"
    & dotnet build (Join-Path $root "tools\EqExtractor") -c Release --nologo -v:minimal
    if ($LASTEXITCODE -ne 0) { Fail "Extractor build failed." }
    Write-Step "Starting the game. It asks where its files are."
    $first = @("--zone", $Zone, "--mobs", "$Mobs")
    if ($Private) { $first += "--private" }
    & $godotExe --path $root "res://Scenes/Main.tscn" -- @first
    if ($LASTEXITCODE -ne 0) { Fail "Game exited with code $LASTEXITCODE" }
    exit 0
}

$zoneJson = Join-Path (Join-Path $Cache $Zone) "zone.json"
$needBake = $Rebake -or (-not (Test-Path -LiteralPath $zoneJson -PathType Leaf))
if (-not $needBake) {
    $builtAt = (Get-Item -LiteralPath $zoneJson).LastWriteTimeUtc
    $stamps = @()
    foreach ($d in @((Join-Path $root "tools\CampCheck.Converter"), (Join-Path $root "Shared"))) {
        if (Test-Path -LiteralPath $d -PathType Container) {
            $stamps += Get-ChildItem -LiteralPath $d -Recurse -File -ErrorAction SilentlyContinue |
                Where-Object { $_.Extension -eq ".cs" -or $_.Extension -eq ".csproj" }
        }
    }
    $manifest = Join-Path $Assets "manifest.json"
    if (Test-Path -LiteralPath $manifest -PathType Leaf) { $stamps += Get-Item -LiteralPath $manifest }
    $worldManifest = Join-Path (Join-Path $Assets "world") "world-manifest.json"
    if (Test-Path -LiteralPath $worldManifest -PathType Leaf) { $stamps += Get-Item -LiteralPath $worldManifest }
    $newest = $stamps | Sort-Object LastWriteTimeUtc -Descending | Select-Object -First 1
    if ($newest -and $newest.LastWriteTimeUtc -gt $builtAt) {
        $needBake = $true
        Write-Host "Cache is older than $($newest.Name); re-baking."
    }
}

# The icons come straight from the EverQuest install. Without it the game draws its own symbols.
if (($Mode -in @("game", "visual", "bake")) -and -not (Test-Path -LiteralPath (Join-Path $Assets "icons\more\index.json") -PathType Leaf)) {
    Write-Step "Copying the icons from the EverQuest install"
    & dotnet run --project $convProj -c Release --no-build -- --icons --assets $Assets
    if ($LASTEXITCODE -ne 0) { Write-Host "WARNING: no EverQuest icons. The game will use its drawn symbols." -ForegroundColor Yellow }
}

# The first extraction made many held items far too large, most epic weapons among them. This writes them again, once.
$heldDone = Join-Path $Assets "held\done.txt"
if (($Mode -in @("game", "visual", "bake")) -and -not (Test-Path -LiteralPath $heldDone -PathType Leaf) -and (Test-Path -LiteralPath (Join-Path $Assets "manifest.json") -PathType Leaf)) {
    Write-Step "Reading the held items from the EverQuest install again (about half a minute, only once)"
    $eqFolder = (Get-Content -LiteralPath (Join-Path $Assets "manifest.json") -Raw | ConvertFrom-Json).source
    & dotnet run --project (Join-Path $root "tools\EqExtractor") -c Release -- --eq $eqFolder --what held --assets $Assets
    if ($LASTEXITCODE -eq 0) { Set-Content -LiteralPath $heldDone -Value "1" -Encoding ASCII }
    else { Write-Host "WARNING: the held items were not read again. Some weapons will be drawn far too large." -ForegroundColor Yellow }
}

# The painting behind the loading screen, from the same install. Without it the screen has a plain background.
if (($Mode -in @("game", "visual", "bake")) -and -not (Test-Path -LiteralPath (Join-Path $Assets "screens\loading.png") -PathType Leaf)) {
    Write-Step "Copying the loading screen painting from the EverQuest install"
    & dotnet run --project $convProj -c Release --no-build -- --loading-art --assets $Assets
    if ($LASTEXITCODE -ne 0) { Write-Host "WARNING: no loading screen painting. The loading screen will have a plain background." -ForegroundColor Yellow }
}

# The moving class pictures of the character creation screen, from the same install. Without them drawn symbols stay.
if (($Mode -in @("game", "visual", "bake")) -and -not (Test-Path -LiteralPath (Join-Path $Assets "classes\class15.png") -PathType Leaf)) {
    Write-Step "Copying the class pictures from the EverQuest install"
    & dotnet run --project $convProj -c Release --no-build -- --class-art --assets $Assets
    if ($LASTEXITCODE -ne 0) { Write-Host "WARNING: no class pictures. Character creation will use drawn symbols." -ForegroundColor Yellow }
}

# The armor of the Vah Shir, which the extractor leaves behind. Without it they show bare fur.
$furArmor = @("lantern", "world", "quarm") | ForEach-Object { Join-Path $Assets "$_\global7\Characters\Textures\kemch0101.png" }
if (($Mode -in @("game", "visual", "bake")) -and -not ($furArmor | Where-Object { Test-Path -LiteralPath $_ -PathType Leaf })) {
    Write-Step "Copying the armor of the Vah Shir from the EverQuest install"
    & dotnet run --project $convProj -c Release --no-build -- --fur-armor --assets $Assets
    if ($LASTEXITCODE -ne 0) { Write-Host "WARNING: no armor for the Vah Shir. They will show bare fur." -ForegroundColor Yellow }
}

$common = @("--zone", $Zone, "--mobs", "$Mobs", "--assets", $Assets, "--cache", $Cache)
if ($Private) { $common += "--private" }

function Invoke-Bake {
    Write-Step "Baking zone '$Zone' with mob '$Mob' (first run or stale cache only)"
    $convArgs = @("run", "--project", $convProj, "-c", "Release", "--no-build", "--",
        "--zone", $Zone, "--mob", $Mob, "--assets", $Assets, "--cache", $Cache)
    & dotnet @convArgs
    if ($LASTEXITCODE -ne 0) {
        Fail "Zone bake failed. Check the converter output above and your local EQ assets at $Assets."
    }
}

# Checks keep a log of their own, so that they never write into the one of a running game.
$checkLog = @("--log-file", (Join-Path ([IO.Path]::GetTempPath()) "camp-check-run-$PID.log"))

function Invoke-SelfTest {
    Write-Step "Running headless self-test ($Mobs mobs)"
    $a = $checkLog + @("--headless", "--path", $root, "--", "--self-test") + $common
    & $godotExe @a
    if ($LASTEXITCODE -ne 0) { Fail "Self-test failed with exit code $LASTEXITCODE" }
}

function Invoke-Game {
    Write-Step "Starting the game (player in zone, $Mobs ambient mobs). Close the game window to return."
    $a = @("--path", $root, "res://Scenes/Main.tscn", "--") + $common
    if ($DrawThread) { $a = @("--render-thread", "separate") + $a }
    if ($Mode -eq "visual") { $a = $checkLog + $a + "--visual-test" }
    & $godotExe @a
    if ($LASTEXITCODE -ne 0) { Fail "Game exited with code $LASTEXITCODE" }
}

function Invoke-AssetAudit {
    Write-Step "Auditing local EQ assets at $Assets"
    $a = @("--headless", "--path", $root, "--", "--asset-audit", "--assets", $Assets, "--cache", $Cache)
    & $godotExe @a
    if ($LASTEXITCODE -ne 0) { Fail "Asset audit failed with exit code $LASTEXITCODE" }
    $report = Join-Path $Cache "asset-audit.txt"
    Write-Host ""
    if (Test-Path -LiteralPath $report -PathType Leaf) { Write-Host "Send this file back: $report" -ForegroundColor Green }
    else { Write-Host "WARNING: asset-audit.txt was not found at $report" -ForegroundColor Yellow }
}

function Invoke-Benchmark {
    Write-Step "Running benchmark (3440x1440, vsync off, shadows on, $Mobs mobs)"
    $report = Join-Path $Cache "benchmark.json"
    if (Test-Path -LiteralPath $report -PathType Leaf) { Remove-Item -LiteralPath $report -Force -ErrorAction SilentlyContinue }
    $a = $checkLog + @("--path", $root, "res://Scenes/Benchmark.tscn", "--") + $common + @("--vsync", "off", "--shadows", "on")
    if ($NoQuit) { $a += "--no-quit" }
    & $godotExe @a
    if ($LASTEXITCODE -ne 0) { Fail "Benchmark exited with code $LASTEXITCODE" }

    if (-not (Test-Path -LiteralPath $report -PathType Leaf)) {
        Write-Host "WARNING: benchmark.json was not found at $report" -ForegroundColor Yellow
        return
    }
    $r = Get-Content -LiteralPath $report -Raw | ConvertFrom-Json
    Write-Host ""
    if ($r.passed) { Write-Host "BENCHMARK PASSED" -ForegroundColor Green }
    else { Write-Host "BENCHMARK FAILED (gate not met)" -ForegroundColor Red }
    Write-Host ("  avg FPS:   {0:0.0}  (need >= {1})" -f [double]$r.avgFps, [double]$r.gateMinAvgFps)
    Write-Host ("  1% low:    {0:0.0} FPS" -f [double]$r.low1Fps)
    Write-Host ("  load:      {0:0.000} s  (need <= {1})" -f [double]$r.loadSeconds, [double]$r.gateMaxLoadSeconds)
    Write-Host ("  window:    {0}x{1}  (need >= 3440x1440)" -f [int]$r.windowWidth, [int]$r.windowHeight)
    Write-Host ("  GPU:       {0}" -f $r.gpuName)
    Write-Host ("  draws:     {0:0} avg; primitives: {1:0} avg" -f [double]$r.avgDrawCalls, [double]$r.avgPrimitives)
    Write-Host ("  zone:      {0} cells, {1:0}x{2:0} m, {3} materials, {4} textures (fallbacks {5})" -f [int]$r.zoneCells, [double]$r.zoneSizeXMeters, [double]$r.zoneSizeZMeters, [int]$r.zoneMaterials, [int]$r.textures, [int]$r.textureFallbacks)
    Write-Host ("  mobs:      {0} (near {1:0} / far {2:0}); near height {3:0.00} m (template {4:0.000} x scale {5:0.0000}; far height {6:0.00} m)" -f [int]$r.mobCount, [double]$r.avgNearMobs, [double]$r.avgFarMobs, [double]$r.nearMobVisualHeightMeters, [double]$r.nearMobTemplateRestHeight, [double]$r.nearMobScale, [double]$r.mobHeightMeters)
    Write-Host ("  report:    {0}" -f $report)
}

if (($needBake -and $Mode -ne "asset-audit") -or $Mode -eq "bake") { Invoke-Bake }
if ($Mode -eq "bake") {
    Write-Host ""
    Write-Host "Bake complete." -ForegroundColor Green
    exit 0
}

if ($Mode -eq "selftest") { Invoke-SelfTest }
elseif ($Mode -eq "asset-audit") { Invoke-AssetAudit }
elseif ($Mode -in @("game", "visual")) { Invoke-Game }
elseif ($Mode -eq "benchmark") { Invoke-Benchmark }
elseif ($Mode -eq "all") {
    Invoke-SelfTest
    Invoke-Benchmark
}

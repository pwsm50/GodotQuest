# Everything a host needs, in one script. The first time it asks a few questions and sets the computer up. After that it only starts
# the server, prepares the zones again after an update, and starts the server again if it ever crashes. docs/hosting.md
param(
    # The program and what goes before "--server". Left out in the installed game.
    [string]$Program = "",
    [string]$Project = "",
    [string]$Version = "",
    # The server's folder, for tests.
    [string]$Data = "",
    # Asks the questions again.
    [switch]$Setup,
    # Started by Windows after signing in, so nobody may be there to answer.
    [switch]$Auto,
    # Only sets up, for tests.
    [switch]$NoStart
)
$ErrorActionPreference = "Stop"
$here = Split-Path -Parent $PSScriptRoot
$installed = -not $Program
if ($installed) { $Program = Join-Path $here "CampCheck.console.exe" }
if (-not $Version -and (Test-Path -LiteralPath (Join-Path $here "version.txt"))) { $Version = (Get-Content -LiteralPath (Join-Path $here "version.txt") -Raw).Trim() }
$before = @("--headless")
if ($Project) { $before += @("--path", $Project) }
$standard = Join-Path $env:APPDATA "Godot\app_userdata\Camp Check\server"
if (-not $Data) { $Data = $standard }
$settings = Join-Path $Data "server.json"
$notes = Join-Path $Data "host.json"
# What the firewall rule and the autostart were called until the game was named CampCheck.
$oldName = "EverQuest server"
$utf8 = New-Object System.Text.UTF8Encoding($false)
New-Item -ItemType Directory -Force -Path $Data | Out-Null

function Step([string]$text) { Write-Host ""; Write-Host "== $text" -ForegroundColor Cyan }
function Warn([string]$text) { Write-Host $text -ForegroundColor Yellow }
function Yes([string]$question) { return (Read-Host "$question [Y/n]") -notmatch '^\s*n' }
function Load([string]$file) {
    if (Test-Path -LiteralPath $file) { return Get-Content -LiteralPath $file -Raw -Encoding UTF8 | ConvertFrom-Json }
    return New-Object PSObject
}
function Put($object, [string]$name, $value) { $object | Add-Member -NotePropertyName $name -NotePropertyValue $value -Force }
function Save($object, [string]$file) { [System.IO.File]::WriteAllText($file, ($object | ConvertTo-Json -Depth 5), $utf8) }
function Has-Zones { return Test-Path -Path (Join-Path $Data "world\cache\*\zone.json") }
# The folder that the game on this computer reads its files from, or nothing.
function Get-Prepared {
    $folder = Join-Path $env:APPDATA "CampCheck\eq-assets"
    # A project keeps them inside itself, see Shared/EqPlace.cs.
    if ($Project -and ((Test-Path -LiteralPath (Join-Path $Project "eq-files\eq-assets")) -or -not (Test-Path -LiteralPath $folder))) { $folder = Join-Path $Project "eq-files\eq-assets" }
    if ($env:CAMPCHECK_EQ_ASSETS) { $folder = $env:CAMPCHECK_EQ_ASSETS }
    else {
        $choice = Join-Path (Split-Path -Parent $standard) "assets.json"
        if (Test-Path -LiteralPath $choice) { try { $folder = (Load $choice).Assets } catch { } }
    }
    if ($folder -and (Test-Path -LiteralPath (Join-Path $folder "manifest.json")) -and -not (Test-Path -LiteralPath (Join-Path $folder "setup-unfinished.txt"))) { return $folder }
}
function Pick-Folder([string]$text) {
    Add-Type -AssemblyName System.Windows.Forms
    $owner = New-Object System.Windows.Forms.Form -Property @{ TopMost = $true }
    $dialog = New-Object System.Windows.Forms.FolderBrowserDialog -Property @{ Description = $text; ShowNewFolderButton = $false }
    try { if ($dialog.ShowDialog($owner) -eq "OK") { return $dialog.SelectedPath } } finally { $owner.Dispose() }
}

function Prepare-Zones {
    Step "Preparing the zones for the server (up to ten minutes the first time)"
    & $Program @before -- --server-files $Data | Out-Host
    if ($LASTEXITCODE -ne 0) { Warn "Not all of that worked. The messages above say why."; return }
    $done = Load $notes
    Put $done "ZonesFor" $Version
    Save $done $notes
}

# The server only needs the ground, walls and water of the zones. They come from this computer's game files, from a folder with
# EverQuest or prepared files, or from a "world" folder that another computer has made.
function Get-Zones {
    if (Get-Prepared) { Prepare-Zones; return }
    if (Has-Zones) { return }
    Step "The zones"
    Write-Host "The server needs the zones of EverQuest. Choose a folder in the window that opens now:"
    Write-Host "  - an EverQuest installation, or files that are ready for this game, or"
    Write-Host "  - the folder ""world"" from a computer that has them ready."
    $folder = Pick-Folder "EverQuest, prepared files, or the folder ""world"""
    if (-not $folder) { Warn "Skipped. Players see each other, but everybody fights creatures of their own. Type setup in the server window to do this later."; return }
    foreach ($world in $folder, (Join-Path $folder "world")) {
        if (Test-Path -Path (Join-Path $world "cache\*\zone.json")) {
            Write-Host "Copying the zones"
            Copy-Item -LiteralPath $world -Destination (Join-Path $Data "world") -Recurse -Force
            return
        }
    }
    Step "Reading the game's files from $folder (up to an hour, only the first time)"
    & $Program @before -- --prepare $folder | Out-Host
    if ($LASTEXITCODE -ne 0) { Warn "That folder did not work. The messages above say why. Type setup in the server window to choose another."; return }
    Prepare-Zones
}

# The two things that need an administrator, in one question from Windows.
function Set-Windows([bool]$lid) {
    $rule = "CampCheck server"
    $target = $Program
    # The console program starts the other one, which is the one that listens.
    if ($target -match '[._]console\.exe$') { $target = $target -replace '[._]console\.exe$', '.exe' }
    $path = $target.Replace("'", "''")
    $command = "Get-NetFirewallRule -DisplayName '$rule', '$oldName' -ErrorAction SilentlyContinue | Remove-NetFirewallRule; "
    # Whoever once pressed Cancel when Windows asked has a rule that blocks, and that one would win.
    $command += "Get-NetFirewallApplicationFilter -Program '$path' -ErrorAction SilentlyContinue | Get-NetFirewallRule | Remove-NetFirewallRule; "
    $command += "New-NetFirewallRule -DisplayName '$rule' -Direction Inbound -Action Allow -Protocol UDP -Profile Any -Program '$path' | Out-Null; "
    if ($lid) { $command += "powercfg /setacvalueindex scheme_current sub_buttons lidaction 0; powercfg /setactive scheme_current" }
    $encoded = [Convert]::ToBase64String([System.Text.Encoding]::Unicode.GetBytes($command))
    Write-Host "Windows asks for permission now. It is for the firewall$(if ($lid) { ' and for the lid' })."
    try { Start-Process powershell -Verb RunAs -Wait -WindowStyle Hidden -ArgumentList "-NoProfile", "-EncodedCommand", $encoded }
    catch { Warn "That was not allowed. If Windows asks about the firewall later, allow it."; return }
    if (-not (Get-NetFirewallRule -DisplayName $rule -ErrorAction SilentlyContinue)) { Warn "The firewall rule could not be made. If Windows asks about the firewall later, allow it." }
}

function Set-Autostart([bool]$on) {
    $link = Join-Path ([Environment]::GetFolderPath("Startup")) "CampCheck server.lnk"
    Remove-Item -LiteralPath (Join-Path ([Environment]::GetFolderPath("Startup")) "$oldName.lnk") -Force -ErrorAction SilentlyContinue
    if (-not $on) { Remove-Item -LiteralPath $link -Force -ErrorAction SilentlyContinue; return }
    $shell = New-Object -ComObject WScript.Shell
    $shortcut = $shell.CreateShortcut($link)
    $start = if ($installed) { Join-Path $PSScriptRoot "Host a server.cmd" } else { Join-Path $Project "server.cmd" }
    $shortcut.TargetPath = $start
    $shortcut.Arguments = "-Auto"
    $shortcut.WorkingDirectory = Split-Path -Parent $start
    $shortcut.Save()
}

function Invoke-Setup {
    Step "Setting up your server. Four questions, then it works by itself."
    $server = Load $settings
    $old = if ($server.Name) { $server.Name } else { "CampCheck" }
    $name = Read-Host "1. Name of the server [$old]"
    Put $server "Name" $(if ($name.Trim()) { $name.Trim() } else { $old })
    $outside = Yes "2. Will anybody play from outside your home?"
    Put $server "Internet" $outside
    if ($outside) {
        Write-Host "   Your home's address changes now and then. A free name from duckdns.org always leads to it."
        Write-Host "   Sign in there, add a name, and copy the name and the token here. Leave the name empty to skip this."
        if (-not $server.DuckName) { Start-Process "https://www.duckdns.org" }
        $duck = Read-Host "   Name$(if ($server.DuckName) { " [$($server.DuckName)]" })"
        if ($duck.Trim()) {
            Put $server "DuckName" ($duck.Trim().ToLowerInvariant() -replace '^https?://', '' -replace '\.duckdns\.org.*$', '')
            Put $server "DuckToken" (Read-Host "   Token").Trim()
        }
    }
    $auto = Yes "3. Start the server by itself whenever you sign in to Windows?"
    $lid = Yes "4. Keep running with the lid closed, while the laptop is plugged in?"
    Save $server $settings
    Set-Autostart $auto
    Set-Windows $lid
    Get-Zones
    $done = Load $notes
    Put $done "Done" $true
    Save $done $notes
}

$state = Load $notes
if ($Setup -or (-not $state.Done -and -not $Auto)) { Invoke-Setup }
elseif ($Version -and $state.ZonesFor -and $state.ZonesFor -ne $Version -and (Get-Prepared)) { Prepare-Zones }
# A server set up under the old name: the program's file has another name now, so the firewall has to let it in again.
if ($state.Done -and -not $Setup -and -not $NoStart) {
    if (Test-Path -LiteralPath (Join-Path ([Environment]::GetFolderPath("Startup")) "$oldName.lnk")) { Set-Autostart $true }
    if (-not $Auto -and (Get-NetFirewallRule -DisplayName $oldName -ErrorAction SilentlyContinue)) { Set-Windows $false }
}
if ($NoStart) { exit 0 }

while ($true) {
    $began = Get-Date
    & $Program @before -- --server --server-data $Data
    $code = $LASTEXITCODE
    if ($code -eq 0) { break }
    if ($code -eq 10) { Invoke-Setup; continue }
    # The setup of a newer version has asked the server to stop, and starts it again.
    if ($code -eq 11) { exit 0 }
    if (((Get-Date) - $began).TotalSeconds -lt 60) { Warn "The server could not run (code $code). The messages above say why."; break }
    Warn "The server ended by accident (code $code). It starts again in ten seconds."
    Start-Sleep -Seconds 10
}
Write-Host ""
if (-not $Auto) { Read-Host "Press Enter to close this window" | Out-Null }
exit $code

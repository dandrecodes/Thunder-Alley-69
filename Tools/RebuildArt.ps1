param(
    [string] $Blender = "$env:ProgramFiles/Blender Foundation/Blender 5.2/blender.exe",
    [string] $Godot = "$env:LOCALAPPDATA/BellflowerNights/BuildTools/Godot_v4.8-stable_mono_win64/Godot_v4.8-stable_mono_win64_console.exe",
    [string[]] $Cars = @(),
    [switch] $OnlyCars,
    [switch] $OnlyProofs,
    [switch] $NoProofs
)
$ErrorActionPreference='Stop'
$root=Split-Path -Parent $PSScriptRoot
$logs=Join-Path $root 'QA/Art'
New-Item -ItemType Directory -Force -Path $logs | Out-Null
if (!(Test-Path -LiteralPath $Godot -PathType Leaf)) { throw 'Pass -Godot with the path to the console edition of Godot 4.8 .NET.' }
if (!$OnlyProofs -and !(Test-Path -LiteralPath $Blender -PathType Leaf)) { throw 'Pass -Blender with the path to Blender 5.2.' }
if ($OnlyProofs -and $NoProofs) { throw 'Choose one of -OnlyProofs and -NoProofs.' }
$ids=@(Get-Content -LiteralPath "$root/Game/Data/vehicles.txt" | Where-Object { $_ -and !$_.StartsWith('#') } | ForEach-Object { $_.Split('|')[0] })
foreach ($id in $Cars) { if ($id -cnotin $ids) { throw "Unknown car ID $id. Check Game/Data/vehicles.txt." } }
$expected=if ($Cars) { $Cars.Count } else { $ids.Count }
function Invoke-BellflowerModel([string]$Script, [string[]]$Models=@()) {
    $log=Join-Path $logs "$Script.log"
    Write-Output "Building $Script"
    & $Blender --background --factory-startup --python-exit-code 1 --python-expr "import sys;sys.path.insert(0,r'Art/Blender')" --python "Art/Blender/$Script.py" -- @Models *> $log
    if ($LASTEXITCODE) { throw "Blender stopped during $Script. See $log." }
}
function Invoke-BellflowerRender([string]$Step,[string]$Size,[string]$Mode,[int]$Count=$expected,[string[]]$Selection=$Cars) {
    $log=Join-Path $logs "$Step.log"
    Write-Output "Rendering $Step"
    & $Godot --path Game --position '58,76' --resolution $Size --disable-vsync --quit-after 8000 -- --models $Mode @Selection *> $log
    if ($LASTEXITCODE -or (Select-String -LiteralPath $log -Pattern '^(SCRIPT )?ERROR:' -Quiet)) { throw "Review failed. See $log." }
    if ($Mode -eq '--panels') {
        if (!(Select-String -LiteralPath $log -Pattern "^PANEL REVIEW $expected cars / 0 flagged parts" -Quiet)) { throw "Check the panel report in $log." }
    } elseif ($Mode -eq '--dash') {
        if (!(Select-String -LiteralPath $log -Pattern "^DASH REVIEW $(2*$expected) cockpit views / 0 issues" -Quiet)) { throw "Check the dashboard report in $log." }
    } elseif ($Mode -in '--fit','--tuned','--boost') {
        $run=$Mode.Substring(2)
        if (!(Select-String -LiteralPath $log -Pattern "^ENGINE REVIEW $run / $expected bodies / [1-9][0-9]* assemblies / 0 issues" -Quiet)) { throw "Check the engine report in $log." }
    } elseif ($Mode -eq '--collectors') {
        if (!(Select-String -LiteralPath $log -Pattern "^COLLECTORS $expected models / [1-9][0-9]* assemblies" -Quiet)) { throw "Check exhaust output in $log." }
    } elseif (@(Select-String -LiteralPath $log -Pattern '^REVIEWED ').Count -ne $Count) {
        throw "Expected $Count cars. See $log."
    }
}
function Import-BellflowerArt([string]$Step) {
    $log=Join-Path $logs "$Step.log"
    & $Godot --headless --path Game --import *> $log
    if ($LASTEXITCODE -or (Select-String -LiteralPath $log -Pattern '^(SCRIPT )?ERROR:' -Quiet)) { throw "Import failed. See $log." }
}
Push-Location -LiteralPath $root
try {
    if (!$OnlyProofs) {
        Invoke-BellflowerModel 'automobiles' $Cars
        if (!$OnlyCars) {
            foreach ($script in 'mill','loose_parts','running_gear','driver','shop_equipment','roadside') { Invoke-BellflowerModel $script }
        }
        Invoke-BellflowerModel 'parked'
        python Tools/FinishMaps.py --panels-only
        if ($LASTEXITCODE) { throw 'Could not bake the panel edges.' }
    }
    $packages=Join-Path (Split-Path -Parent $Godot) 'GodotSharp/Tools/nupkgs'
    dotnet build Game/BellflowerNights.csproj --source $packages --nologo
    if ($LASTEXITCODE) { throw 'Game build failed.' }
    Import-BellflowerArt 'import-models'
    if (!$NoProofs) {
        Invoke-BellflowerRender 'panels' '640x360' '--panels'
        Invoke-BellflowerRender 'dashboard' '1280x720' '--dash'
        foreach ($mode in 'fit','tuned','boost') {
            Invoke-BellflowerRender $mode '640x360' "--$mode"
        }
        # Keep the full collector data intact during partial art builds.
        if (!$Cars) { Invoke-BellflowerRender 'collectors' '640x360' '--collectors' }
        Invoke-BellflowerRender 'fleet' '1600x900' '--angles'
        Invoke-BellflowerRender 'windows' '1280x720' '--windows'
        Invoke-BellflowerRender 'glazing' '1280x720' '--glazing'
        foreach ($mode in 'seams','elevations','lamps','trim','close','finish','pipes') {
            Invoke-BellflowerRender $mode '1600x900' "--$mode"
        }
        $details=@('210','charger','mustang','rambler' | Where-Object { !$Cars -or $_ -in $Cars })
        if ($details.Count) {
            Invoke-BellflowerRender 'details' '1600x900' '--details' $details.Count $details
        }
        Invoke-BellflowerRender 'newspaper' '576x324' '--print'
        Import-BellflowerArt 'import-newspaper'
        if ($Cars) { python Tools/ModelReview.py }
        else { python Tools/ModelReview.py --complete }
        if ($LASTEXITCODE) { throw 'Could not build the comparison sheet.' }
    }
    Write-Output "Finished $expected cars. See $logs for the logs."
} finally { Pop-Location }

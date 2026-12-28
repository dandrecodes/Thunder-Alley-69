param(
    [string] $Godot = "$env:LOCALAPPDATA/BellflowerNights/BuildTools/Godot_v4.8-stable_mono_win64/Godot_v4.8-stable_mono_win64_console.exe",
    [string] $Destination,
    [switch] $SkipTests
)
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$game = Join-Path $root 'Game'
$logs = Join-Path $root 'QA/Export'
if (!$Destination) { $Destination = Join-Path $root 'Build/Thunder Alley 69' }
$output = [IO.Path]::GetFullPath($Destination)
$exe = Join-Path $output 'Thunder Alley 69.exe'
# Godot keeps an index of pack offsets for the entire session. Replacing the
# pack under a running game can make later scene loads read unrelated bytes.
function Assert-BellflowerDestinationIdle {
    $running = Get-Process -Name 'Thunder Alley 69' -ErrorAction SilentlyContinue |
        Where-Object { $_.Path -eq $exe }
    if ($running) {
        throw "Thunder Alley is running from $output. Close that copy or use -Destination to build in a different folder."
    }
}
Assert-BellflowerDestinationIdle
New-Item -ItemType Directory -Force -Path $logs, "$output/Licenses" | Out-Null
if (!(Test-Path -LiteralPath $Godot -PathType Leaf)) { throw 'Pass -Godot with the path to Godot 4.8 .NET.' }
if (!$SkipTests) {
    dotnet run --project "$root/Tests" -c Release
    if ($LASTEXITCODE) { throw 'Simulation checks failed.' }
    dotnet run --project "$root/Tests" -c Release -- --audio
    if ($LASTEXITCODE) { throw 'Engine checks failed.' }
}
$bundledPackages = Join-Path (Split-Path -Parent $Godot) 'GodotSharp/Tools/nupkgs'
dotnet build "$game/BellflowerNights.csproj" --source "$bundledPackages" --nologo
if ($LASTEXITCODE) { throw 'Game build failed.' }

# Start the actual editor directly. The console launcher can stay open while
# a .NET build server has an inherited pipe even after the project is written.
$editor = $Godot -replace '_console\.exe$','.exe'
if (!(Test-Path -LiteralPath $editor -PathType Leaf)) { $editor=$Godot }
function Invoke-BellflowerExportStep([string]$Step,[string[]]$Flags) {
    $log = Join-Path $logs "$Step.log"
    $runArgs = @('--headless','--path',('"' + $game + '"'),'--log-file',('"' + $log + '"')) + $Flags
    $process = Start-Process -FilePath $editor -ArgumentList $runArgs -WindowStyle Hidden -PassThru
    $process.WaitForExit()
    if ($process.ExitCode -ne 0 -or !(Test-Path -LiteralPath $log) -or
        (Select-String -LiteralPath $log -Pattern '^(SCRIPT )?ERROR:' -Quiet)) {
        throw "Godot failed during $Step. See $log."
    }
}
Invoke-BellflowerExportStep 'import' @('--import')
Assert-BellflowerDestinationIdle
Invoke-BellflowerExportStep 'export' @('--export-release','"Windows Desktop"',('"' + $exe + '"'))
Copy-Item -Path "$root/Documents/Licenses/*.txt" -Destination "$output/Licenses" -Force
# Players can replace individual effects alongside the executable.
$sounds = Join-Path $output 'Sounds'
New-Item -ItemType Directory -Force -Path $sounds | Out-Null
foreach ($clip in Get-ChildItem -LiteralPath "$root/Sounds" -File -Filter '*.wav') {
    $target = Join-Path $sounds $clip.Name
    if (!(Test-Path -LiteralPath $target)) {
        Copy-Item -LiteralPath $clip.FullName -Destination $target
    }
}
Copy-Item -LiteralPath "$root/Sounds/Read me.txt" -Destination $sounds -Force
foreach ($station in 'Surf','Blues','Rock') {
    New-Item -ItemType Directory -Force -Path "$output/Radio/$station" | Out-Null
    Copy-Item -Path "$root/Radio/$station/*.mp3" -Destination "$output/Radio/$station" -Force
}
$dotnetHome = Split-Path -Parent (Get-Command dotnet -CommandType Application | Select-Object -First 1).Source
foreach ($name in 'LICENSE.txt','ThirdPartyNotices.txt') {
    Copy-Item -LiteralPath "$dotnetHome/$name" -Destination "$output/Licenses/dotnet-$name" -Force
}
if (Test-Path -LiteralPath "$root/Documents/Driver's handbook.md") {
    Copy-Item -LiteralPath "$root/Documents/Driver's handbook.md" -Destination "$output/Read me.txt" -Force
}
$data = Join-Path $output 'data_BellflowerNights_windows_x86_64'
foreach ($file in $exe, [IO.Path]::ChangeExtension($exe, 'pck'), "$data/BellflowerNights.dll", "$data/BellflowerEngine.dll", "$data/coreclr.dll", "$output/Licenses/firing-order.txt") {
    if (!(Test-Path -LiteralPath $file -PathType Leaf)) { throw "Missing $file." }
}
Write-Output "Ready to play from $exe"

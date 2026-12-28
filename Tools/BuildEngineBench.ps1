param(
    [string]$Godot = "$env:LOCALAPPDATA/BellflowerNights/BuildTools/Godot_v4.8-stable_mono_win64/Godot_v4.8-stable_mono_win64_console.exe"
)
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$stage = Join-Path $root 'QA/EngineExport'
$game = Join-Path $stage 'Game'
$output = Join-Path $root 'Build/Engine Test'
$exe = Join-Path $output 'Bellflower Engine Test.exe'
if (-not (Test-Path -LiteralPath $Godot -PathType Leaf)) { throw 'Pass -Godot with the path to the Godot 4.8 .NET console executable.' }

# Export a separate entry point without changing the game's start scene or project files.
$patterns = @(
    'Native/FiringOrder/Bridge.cpp', 'Native/FiringOrder/FiringOrder.targets', 'Native/FiringOrder/build.cmd',
    'Native/FiringOrder/vendor/firing-order.cpp', 'Native/FiringOrder/WearAudio.h', 'Native/FiringOrder/V8Tone.h',
    'Documents/Licenses/firing-order.txt',
    'Game/BellflowerNights.csproj', 'Game/BellflowerNights.sln', 'Game/export_presets.cfg', 'Game/EngineBench.tscn',
    'Game/Core/*.cs*', 'Game/Core/Audio/*.cs*', 'Game/Code/Audio/*.cs*',
    'Game/Code/World/CarModel.cs*', 'Game/Code/World/Shop.cs*', 'Game/Code/World/Atmosphere.cs*',
    'Game/Data/engines.txt', 'Game/Data/vehicles.txt', 'Game/Assets/Cars/*.glb*',
    'Game/Assets/Materials/*.gdshader*', 'Game/Assets/Materials/concrete_floor_worn_02*',
    'Game/Assets/Materials/grey_plaster_Diffuse*', 'Game/Assets/Materials/rusty_metal_02_Diffuse*',
    'Game/Assets/World/small_workshop.hdr*', 'Game/Assets/Fonts/BarlowCondensed-SemiBold.ttf*',
    'Game/Assets/Fonts/BarlowCondensed-Bold.ttf*', 'Game/Assets/Fonts/BarlowSemiCondensed-SemiBold.ttf*',
    'Game/Assets/Fonts/Yellowtail-Regular.ttf*'
)
foreach ($pattern in $patterns) {
    $dest = Join-Path $stage (Split-Path -Parent $pattern)
    New-Item -Path $dest -ItemType Directory -Force | Out-Null
    Copy-Item -Path (Join-Path $root $pattern) -Destination $dest -Force
}
$project = Get-Content -LiteralPath (Join-Path $root 'Game/project.godot') -Raw
$project = $project -replace '(?m)^run/main_scene=.*$', 'run/main_scene="res://EngineBench.tscn"'
$project = $project -replace '(?m)^(config/name|config/custom_user_dir_name)="[^"]*"', '$1="Bellflower Engine Test"'
[IO.File]::WriteAllText((Join-Path $game 'project.godot'), $project)
New-Item -Path "$output/Licenses" -ItemType Directory -Force | Out-Null
foreach ($license in 'Art', 'godot', 'godot-copyright', 'barlowcondensed', 'barlowsemicondensed', 'yellowtail', 'firing-order') {
    Copy-Item -LiteralPath "$root/Documents/Licenses/$license.txt" -Destination "$output/Licenses" -Force
}

dotnet build "$game/BellflowerNights.csproj"
if ($LASTEXITCODE) { throw 'The preview failed to compile.' }
& $Godot --headless --path $game --import --log-file "$stage/import.log"
if ($LASTEXITCODE -or (Select-String -LiteralPath "$stage/import.log" -Pattern '^(SCRIPT )?ERROR:' -Quiet)) {
    throw "Godot could not import the preview assets. See $stage/import.log."
}
& $Godot --headless --path $game --export-release 'Windows Desktop' $exe --log-file "$stage/export.log"
if ($LASTEXITCODE -or (Select-String -LiteralPath "$stage/export.log" -Pattern '^(SCRIPT )?ERROR:' -Quiet)) {
    throw "Godot could not export the Windows preview. See $stage/export.log."
}
$data = Join-Path $output 'data_BellflowerNights_windows_x86_64'
foreach ($file in $exe, [IO.Path]::ChangeExtension($exe, 'pck'), "$data/BellflowerNights.dll", "$data/BellflowerEngine.dll") {
    if (-not (Test-Path -LiteralPath $file -PathType Leaf)) { throw "Missing export file $file." }
}
Write-Output $exe

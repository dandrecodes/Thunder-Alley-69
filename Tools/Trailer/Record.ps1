# Record the editor-only shots used in the trailer with Godot Movie Maker.
param(
    [string] $Godot = "$env:LOCALAPPDATA/BellflowerNights/BuildTools/Godot_v4.8-stable_mono_win64/Godot_v4.8-stable_mono_win64.exe",
    [string] $Destination,
    [string[]] $Take
)
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent (Split-Path -Parent $PSScriptRoot)
$game = Join-Path $root 'Game'
if (!$Destination) { $Destination = Join-Path $root 'QA/Trailer/Takes' }
if (!(Test-Path -LiteralPath $Godot -PathType Leaf)) { throw 'Pass the path to the Godot 4.8 .NET editor with -Godot.' }
$reels = [ordered]@{
    'starter-pair' = @('starter')
    'paired' = @('paired')
    'passes' = @('passes')
    'passes-wet' = @('passes', '--rain')
    'shop' = @('shop')
    'alameda-sunset' = @('alameda')
    'line' = @('line')
    'showdown' = @('showdown')
    'boulevard' = @('boulevard', '--rain')
    'canyon' = @('canyon', '--rolling')
    'bluff' = @('bluff')
    'sun' = @('sun')
    'foundry' = @('foundry')
}
if (!$Take) { $Take = $reels.Keys }
foreach ($name in $Take) {
    if (!$reels.Contains($name)) { throw "Unknown take $name." }
    if (Test-Path -LiteralPath (Join-Path $Destination $name)) {
        throw "$name already exists. Choose a new -Destination for the retake."
    }
}
$settings = Join-Path $game 'override.cfg'
$display = "[display]`n`nwindow/size/window_width_override=1920`nwindow/size/window_height_override=1080`n"
$previous = $env:BELLFLOWER_CAPTURE
# The editor's movie writer uses the project's window size when it starts.
# CreateNew refuses to overwrite a developer's existing override.
$stream = [IO.File]::Open($settings, [IO.FileMode]::CreateNew)
try {
    $bytes = [Text.Encoding]::UTF8.GetBytes($display)
    $stream.Write($bytes, 0, $bytes.Length)
    $stream.Dispose()
    foreach ($name in $Take) {
        $out = (New-Item -ItemType Directory -Path (Join-Path $Destination $name)).FullName
        $movie = Join-Path $out 'Rush.avi'
        $log = Join-Path $out 'run.log'
        $env:BELLFLOWER_CAPTURE = $out
        $flags = @('--path', ('"' + $game + '"'), '--resolution', '1920x1080', '--disable-vsync',
            '--fixed-fps', '60', '--write-movie', ('"' + $movie + '"'), '--quit-after', '35000',
            '--log-file', ('"' + $log + '"'), '--', '--tour', '--reel') + $reels[$name]
        Write-Host "Recording $name"
        $run = Start-Process -FilePath $Godot -ArgumentList $flags -WindowStyle Hidden -Wait -PassThru
        if ($run.ExitCode -or !(Test-Path -LiteralPath $movie) -or
            !(Select-String -LiteralPath $log -Pattern 'RESULT passed' -Quiet) -or
            !(Select-String -LiteralPath $log -Pattern '1920.1080 @ 60 FPS' -Quiet) -or
            (Select-String -LiteralPath $log -Pattern 'ERROR' -Quiet)) {
            throw "Recording failed. See $log."
        }
    }
} finally {
    $stream.Dispose()
    $env:BELLFLOWER_CAPTURE = $previous
    if ((Test-Path -LiteralPath $settings) -and [IO.File]::ReadAllText($settings) -ceq $display) {
        Remove-Item -LiteralPath $settings
    }
}

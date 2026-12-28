param(
    [string] $Game,
    [string] $Resolution='1280x720',
    [string] $Name='Windows',
    [string[]] $Checks=@(),
    [int] $Frames=10000,
    [ValidateRange(0,240)][int] $FixedFps=0
)
$ErrorActionPreference='Stop'
$root = Split-Path -Parent $PSScriptRoot
if (!$Game) { $Game = Join-Path $root 'Build/Thunder Alley 69/Thunder Alley 69.exe' }
if (!(Test-Path -LiteralPath $Game -PathType Leaf)) { throw "Export not found at $Game" }
if ($Name -notmatch '^[A-Za-z0-9_.-]+$' -or $Name.StartsWith('.')) { throw 'Choose a short folder name.' }
$out = Join-Path $root "QA/$Name"
New-Item -ItemType Directory -Path $out -Force | Out-Null
$log = [IO.Path]::Combine($out,'run-'+[DateTime]::UtcNow.ToString('yyyyMMdd-HHmmss-ffff')+'.log')
$settings = $env:BELLFLOWER_CAPTURE
try {
    $env:BELLFLOWER_CAPTURE=$out
    $options=@('--resolution',$Resolution,'--position','48,76','--disable-vsync','--quit-after',"$Frames",'--log-file',('"' + $log + '"'))
    if ($FixedFps) { $options+=@('--fixed-fps',"$FixedFps") }
    $options+=@('--','--tour')+$Checks
    $app = Start-Process -FilePath $Game -ArgumentList $options -WindowStyle Hidden -PassThru -Wait
    Select-String -LiteralPath $log -Pattern '^(TEST |RESULT |ERROR|WARNING|TIGHT|METRIC|PERF|CLEARANCE|FRAMING|COLLISION)' | ForEach-Object { $_.Line }
    if ($app.ExitCode -ne 0 -or !(Select-String -LiteralPath $log -Pattern '^RESULT passed' -Quiet) -or
        (Select-String -LiteralPath $log -Pattern '^(SCRIPT )?ERROR:' -Quiet)) {
        throw "The Windows game failed its checks. See $log."
    }
    Write-Output "Verified $Game. Results saved to $out."
} finally { $env:BELLFLOWER_CAPTURE=$settings }

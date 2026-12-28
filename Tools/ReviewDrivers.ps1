param(
    [string] $Game,
    [string[]] $Cars=@('f100','mustang','210'),
    [string] $Name='CastRide',
    [switch] $SweepOnly
)
$ErrorActionPreference='Stop'
$root=Split-Path -Parent $PSScriptRoot
if (!$Game) { $Game=Join-Path $root 'Build/Thunder Alley 69/Thunder Alley 69.exe' }
if ($Name -notmatch '^[a-zA-Z0-9_-]+$') { throw 'Use a short folder name for the review.' }
$folder=(New-Item -ItemType Directory -Force -Path (Join-Path $root "QA/$Name")).FullName
$ids=Get-Content -LiteralPath (Join-Path $root 'Game/Data/vehicles.txt') | Where-Object { $_ -and !$_.StartsWith('#') } | ForEach-Object { $_.Split('|')[0] }
foreach ($id in $Cars) { if ($id -cnotin $ids) { throw "Unknown car key $id" } }
function Invoke-DriverCheck([string]$Step,[string[]]$Options) {
    $log=Join-Path $folder "$Step.log"
    $flags=@('--audio-driver','Dummy','--log-file',('"'+$log+'"'),'--quit-after',"$($Cars.Count*105+300)")+$Options
    $app=Start-Process -FilePath $Game -ArgumentList $flags -WindowStyle Hidden -Wait -PassThru
    if ($app.ExitCode -or (Select-String -LiteralPath $log -Pattern '^(SCRIPT )?ERROR:' -Quiet)) { throw "Driver check failed. See $log." }
    $records=Select-String -LiteralPath $log -Pattern '^DRIVER ' | ForEach-Object { $_.Line }
    if ($Step -eq 'sweep' -and $records -notmatch "^DRIVER SWEEP $($ids.Count) models, $($ids.Count*83) poses,") { throw "Incomplete sweep. See $log." }
    if ($Step -eq 'stills') {
        foreach ($id in $Cars) {
            if ("DRIVER REVIEW $id" -notin $records) { throw "Missing driver views for $id. See $log." }
        }
    }
    $records
}
$prior=$env:BELLFLOWER_CAPTURE
try {
    $env:BELLFLOWER_CAPTURE=$folder
    Invoke-DriverCheck 'sweep' @('--headless','--','--drivers','--sweep')
    if (!$SweepOnly) {
        Invoke-DriverCheck 'stills' (@('--resolution','1600x900','--position','-3500,-3000','--disable-vsync','--','--drivers')+$Cars)
    }
} finally { $env:BELLFLOWER_CAPTURE=$prior }

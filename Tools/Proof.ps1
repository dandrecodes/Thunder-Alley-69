param(
    [string]$Folder="QA/Photos",
    [string]$Pattern="*.jpg",
    [int]$Width=288, [int]$Height=172, [int]$Columns=4,
    [string]$Dest="QA/proof.jpg",
    [string]$Match="."
)
# Viewport for inspecting a batch of reference photographs or raw engine captures side by side.
Add-Type -AssemblyName System.Drawing
$items = @(Get-ChildItem -LiteralPath $Folder -File -Filter $Pattern | Where-Object { $_.Name -match $Match } | Sort-Object Name)
if ($items.Count -eq 0) { throw "No frames selected." }
$canvas=[Drawing.Bitmap]::new($Width*$Columns,($Height+22)*[Math]::Ceiling($items.Count/$Columns))
$g=[Drawing.Graphics]::FromImage($canvas)
$g.Clear([Drawing.Color]::FromArgb(26,26,26))
$g.InterpolationMode=[Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
$font=[Drawing.Font]::new("Consolas",11)
for($i=0;$i -lt $items.Count;$i++) {
    $x=($i%$Columns)*$Width
    $y=[Math]::Floor($i/$Columns)*($Height+22)
    $g.DrawString($items[$i].BaseName,$font,[Drawing.Brushes]::AntiqueWhite,$x+2,$y+$Height)
    try {
        $p=[Drawing.Image]::FromFile($items[$i].FullName)
        $ratio=[Math]::Min($Width/$p.Width,$Height/$p.Height)
        $w=$ratio*$p.Width
        $h=$ratio*$p.Height
        $g.DrawImage($p,[Drawing.RectangleF]::new($x+($Width-$w)/2,$y+($Height-$h)/2,$w,$h))
        $p.Dispose()
    } catch { Write-Output ("Could not preview " + $items[$i].Name) }
}
$canvas.Save([System.IO.Path]::GetFullPath($Dest),[Drawing.Imaging.ImageFormat]::Jpeg)
$g.Dispose()
$font.Dispose()
$canvas.Dispose()

param([switch]$Before,[switch]$Compare,[switch]$Triptych,[string[]]$Cars=@(),[ValidateSet('side','rear','front')][string]$Angle='side')
$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.Drawing
$root=Split-Path -Parent $PSScriptRoot
$out=Join-Path $root 'QA/Rooflines'
$null=New-Item -ItemType Directory -Force -Path $out
$sources=@{}
foreach($line in Get-Content "$root/QA/Realism/ProfileSources.txt"){
    $key,$view,$path,$url=$line.Split('|')
    if($view -eq $Angle){$sources[$key]=$path}
}
$entries=@(Get-Content "$root/QA/Realism/HubCenters.txt" | Where-Object {$_ -and !($_.StartsWith('#')) -and (!$Cars -or $_.Split('|')[0] -in $Cars)})
$w=520
$h=197
$font=[Drawing.Font]::new('Consolas',11)
$labels=@{}
foreach($line in Get-Content "$root/Game/Data/vehicles.txt"){
    if(!$line -or $line.StartsWith('#')){continue}
    $key,$year,$make,$name,$other=$line.Split('|')
    $labels[$key]="$year $make $name"
}
$columns=if($Triptych){3}else{2}
$prefix=if($Triptych){'Profiles'}elseif($Compare){'Changes'}elseif($Before){'Original'}else{'Review'}
if($Angle -ne 'side'){$prefix+="-$Angle"}
for($page=0;$page*8 -lt $entries.Count;$page++){
    $rows=[Math]::Min(8,$entries.Count-$page*8)
    $sheet=[Drawing.Bitmap]::new($w*$columns,($h+20)*$rows)
    $g=[Drawing.Graphics]::FromImage($sheet)
    $g.Clear([Drawing.Color]::FromArgb(25,28,31))
    $g.InterpolationMode=[Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
    for($j=0;$j -lt $rows;$j++){
        $row=$entries[$page*8+$j].Split('|')
        $key=$row[0]
        $y=$j*($h+20)
        for($i=0;$i -lt $columns;$i++){
            $photo=$i -eq 0 -and !$Compare
            if($photo){$path=$sources[$key];$caption='Photo'}
            elseif($Before -or $i -lt $columns-1){$path="QA/Rooflines/Before/$key-$Angle.png";$caption='Before'}
            else{$path="QA/Fleet/$key-$Angle.png";$caption='Current'}
            $file=Join-Path $root $path
            $buffer=$null
            if($file.EndsWith('.webp')){
                Add-Type -AssemblyName PresentationCore
                $buffer=[IO.MemoryStream]::new()
                $encoder=[Windows.Media.Imaging.PngBitmapEncoder]::new()
                $encoder.Frames.Add([Windows.Media.Imaging.BitmapFrame]::Create([Uri]$file))
                $encoder.Save($buffer)
                $buffer.Position=0
                $im=[Drawing.Image]::FromStream($buffer)
            }else{$im=[Drawing.Image]::FromFile($file)}
            $offset=if($photo){1}else{7}
            $iw,$ih,$ax,$ay,$bx,$by=[double[]]$row[$offset..($offset+5)]
            $sign=[Math]::Sign($bx-$ax)
            $zoom=361/[Math]::Sqrt(($bx-$ax)*($bx-$ax)+($by-$ay)*($by-$ay))
            $g.SetClip([Drawing.Rectangle]::new($i*$w,$y,$w,$h))
            if($Angle -ne 'side'){
                $factor=[Math]::Min($w/$im.Width,$h/$im.Height)
                $g.DrawImage($im,[single]($i*$w+($w-$im.Width*$factor)/2),[single]$y,[single]($im.Width*$factor),[single]($im.Height*$factor))
            }else{
            $g.TranslateTransform($i*$w+67,$y+213)
            $g.RotateTransform(-[Math]::Atan2(($by-$ay),[Math]::Abs($bx-$ax))*180/[Math]::PI)
            $g.ScaleTransform($zoom*$sign,$zoom)
            $g.DrawImage($im,[single](-$ax),[single](-$ay),[single]$iw,[single]$ih)
            $g.ResetTransform()
            }
            $g.ResetClip()
            $g.DrawString("$caption   $($labels[$key])",$font,[Drawing.Brushes]::White,$i*$w+6,$y+$h)
            $im.Dispose()
            if($buffer){$buffer.Dispose()}
        }
    }
    $sheet.Save("$out/$prefix-$page.jpg",[Drawing.Imaging.ImageFormat]::Jpeg)
    $g.Dispose()
    $sheet.Dispose()
}
$font.Dispose()

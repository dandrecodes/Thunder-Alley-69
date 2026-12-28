param([switch]$After,[string[]]$Cars=@(),[int]$Width=400,[string]$Name='Audit',[switch]$Straight,
      [ValidateSet('front','rear','both')][string]$View='both')
$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.Drawing
$root=Split-Path -Parent $PSScriptRoot
$out=Join-Path $root 'QA/Ends'
$null=New-Item -ItemType Directory -Force -Path $out
$photos=@{}
foreach($line in Get-Content "$root/QA/Realism/ProfileSources.txt"){
    $key,$photoView,$path,$url=$line.Split('|')
    $photos["$key-$photoView"]=$path
}
$prefix=$Name
$w=$Width
$h=[int]($w*.53)
$font=[Drawing.Font]::new('Consolas',10)
$cols=if($After){3}else{2}
$angles=@(if($View -eq 'both'){'front','rear'}else{$View})
$entries=@(Get-Content "$root/Game/Data/vehicles.txt" | Where-Object {$_ -and !($_.StartsWith('#')) -and (!$Cars -or $_.Split('|')[0] -in $Cars)})
foreach($page in 0..([int][Math]::Ceiling($entries.Count/7)-1)){
    $rows=[Math]::Min(7,$entries.Count-$page*7)
    $sheet=[Drawing.Bitmap]::new($w*$angles.Count*$cols+6*($angles.Count-1),($h+20)*$rows)
    $g=[Drawing.Graphics]::FromImage($sheet)
    $g.Clear([Drawing.Color]::FromArgb(25,28,31))
    $g.InterpolationMode=[Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
    for($j=0;$j -lt $rows;$j++){
        $key,$year,$make,$nameplate,$other=$entries[$page*7+$j].Split('|')
        $y=$j*($h+20)
        foreach($angle in $angles){
            $cam=if($angle -eq 'front'){'headon'}else{'back'}
            if(!$Straight){
                if($angle -eq 'front' -and $key -in ('210 charger willys f100 belair delivery comet tempest custom avanti corvette cyclone rambler'.Split())){$cam='face'}
                if($angle -eq 'rear' -and $key -in ('falcon deuce dart willys f100 rambler elcamino biscayne catalina galaxie savoy avanti barracuda javelin 442'.Split())){$cam='tails'}
            }
            for($i=0;$i -lt $cols;$i++){
                $x=$w*$i
                if($angle -eq 'rear' -and $angles.Count -eq 2){$x+=$w*$cols+6}
                if($i -eq 0){$path=$photos["$key-$angle"];$label="$year $make $nameplate"}
                elseif($i -eq 1){$path="QA/Ends/Before/$key-$cam.png";$label='Before'}
                else{$path="QA/Fleet/$key-$cam.png";$label='Current'}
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
                $factor=if($i -eq 0){[Math]::Min($w/$im.Width,$h*1.22/$im.Height)}else{1.19*$w/$im.Width}
                $g.SetClip([Drawing.Rectangle]::new($x,$y,$w,$h))
                $g.DrawImage($im,[single]($x+($w-$im.Width*$factor)/2),[single]($y+($h-$im.Height*$factor)/2),[single]($im.Width*$factor),[single]($im.Height*$factor))
                $g.SetClip([Drawing.Rectangle]::new($x,$y+$h,$w,20))
                $g.DrawString($label,$font,[Drawing.Brushes]::White,$x+5,$y+$h)
                $g.ResetClip()
                $im.Dispose()
                if($buffer){$buffer.Dispose()}
            }
        }
    }
    $sheet.Save("$out/$prefix-$page.jpg",[Drawing.Imaging.ImageFormat]::Jpeg)
    $g.Dispose()
    $sheet.Dispose()
}
$font.Dispose()

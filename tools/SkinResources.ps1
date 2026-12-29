# Call from the project root. Emit only csc /resource switches on stdout.
# Order matters. The original 34 PNG resources form the reusable 8.0.5 block.
[CmdletBinding()]
param([Parameter(Mandatory=$true)][string]$Framework,[Parameter(Mandatory=$true)][string]$CacheRoot)
$ErrorActionPreference='Stop'
$skins=[ordered]@{
    apricot=10; tux=10; curl=12; selkirk=12
    matcha=24; taro=16; berry=54; pudding=40
    qinghua=12; maple=12; ink=12; sun=12; round=12
    somali=14; chart=14; khao=14; orient=14
    burm=14; toyger=14; birman=14; laperm=14
    panda=14; ginkgo=14; fern=14; crane=14
    lagoon=14; reef=14; whale=14; nacre=14
    melon=14; yuzu=14; mintchip=14; pitaya=14
    ruby=14; frost=14; volta=14; circuit=14
}
# Keep the original 34-resource block unchanged for in-app patching.
# Full-size packed sheets keep antialiased coverage on the original grid.
# Give additional bits to very fine stripes and strongly coloured fur.
$normalQuality=60
$qualityMap=@{ qinghua=75; round=71; circuit=67; melon=67; ruby=67; toyger=67; volta=67; sun=67 }
$files=Get-ChildItem -Path 'assets\original','assets\breeds' -File -Filter '*.png'
foreach($file in $files){
    if(!$skins.Contains($file.BaseName)){"/resource:$($file.FullName),$($file.Name)"}
}
$packer=$null
$length=0
foreach($key in $skins.Keys){
    $inputPath="assets\breeds\$key.png"
    $packed="assets\breeds\$key.lwskin"
    if(Test-Path -LiteralPath $inputPath -PathType Leaf){
        if(!$packer){
            $sources=@('app\SkinTexture.cs','tools\PackSkins.cs','tools\OptimizeSkinJpeg.cs')
            $fingerprint=($sources | ForEach-Object {(Get-FileHash -LiteralPath $_).Hash.Substring(0,12)}) -join ''
            $dir=Join-Path $CacheRoot "skinpack\$fingerprint"
            [void][IO.Directory]::CreateDirectory($dir)
            $packer=Join-Path $dir 'PackSkins.exe'
            if(!(Test-Path -LiteralPath $packer)){
                & "$Framework\csc.exe" /nologo /optimize+ /utf8output /codepage:65001 /target:exe "/out:$packer" "/lib:$Framework\WPF" /r:PresentationCore.dll,WindowsBase.dll,System.Xaml.dll @sources | Out-Host
                if($LASTEXITCODE){throw 'Could not build texture packer.'}
            }
        }
        $floor=$skins[$key]
        $quality=if($qualityMap.ContainsKey($key)){$qualityMap[$key]}else{$normalQuality}
        $hash=(Get-FileHash -LiteralPath $inputPath).Hash.Substring(0,24)
        $packed=Join-Path $dir "$key-$hash-$quality-$floor.lwskin"
        if(!(Test-Path -LiteralPath $packed)){
            $temp="$packed.$PID.tmp"
            & $packer $inputPath $temp $quality $floor | Out-Host
            if($LASTEXITCODE){throw "Packing $key failed."}
            Move-Item -LiteralPath $temp -Destination $packed -Force
        }
    }
    $resource=Get-Item -LiteralPath $packed
    $length+=$resource.Length
    "/resource:$($resource.FullName),$key.lwskin"
}
Write-Host "Packed $($skins.Count) skins ($length bytes)"

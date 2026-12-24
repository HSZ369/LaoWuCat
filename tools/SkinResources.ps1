# Call from the project root. Emit only csc /resource switches on stdout.
# Order matters. The original 34 PNG resources form the reusable 8.0.5 block.
[CmdletBinding()]
param([Parameter(Mandatory=$true)][string]$Framework,[Parameter(Mandatory=$true)][string]$CacheRoot)
$ErrorActionPreference='Stop'
$skins=[ordered]@{
    apricot=10; tux=10; curl=12; selkirk=12
    matcha=24; taro=16; berry=54; pudding=40
    qinghua=12; maple=12; ink=12; sun=12; round=12
}
# Preserve the original PNG atlas and full alpha resolution. Budget the
# other 13 packed textures to fit the 8 MiB patch cap of older clients.
$normalQuality=91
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
            $sources=@('app\SkinTexture.cs','tools\PackSkins.cs')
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
        $quality=if($key -eq 'round'){94}else{$normalQuality}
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
